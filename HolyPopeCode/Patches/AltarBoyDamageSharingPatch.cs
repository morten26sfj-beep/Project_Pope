using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using HarmonyLib;
using HolyPope.HolyPopeCode.Monsters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace HolyPope.HolyPopeCode.Patches;

/// <summary>
/// How one Pope's incoming damage is split between his Altar Boys.
/// </summary>
internal sealed class AltarBoyPopeShare
{
    public required Creature Pope { get; init; }

    // The Altar Boy the game itself redirects to (the newest one).
    public Creature? FirstTarget { get; set; }

    public decimal FirstShare { get; set; }

    // The other Altar Boys, hit afterwards by this patch.
    public List<(Creature Target, decimal Amount)> AdditionalHits { get; } = new();
}

/// <summary>
/// State for one CreatureCmd.Damage call. Enemy attacks target ALL players,
/// so in multiplayer one call can hit several Popes. Each gets his own split.
/// </summary>
internal sealed class AltarBoyDamageContext
{
    // A List (not a Dictionary) so the order is the same on every client.
    public List<AltarBoyPopeShare> Popes { get; } = new();

    public bool IsRedirecting { get; set; }

    public AltarBoyPopeShare? GetShare(Creature pope)
        => Popes.FirstOrDefault(share => share.Pope == pope);

    public AltarBoyPopeShare? GetShareByFirstTarget(Creature altarBoy)
        => Popes.FirstOrDefault(share => share.FirstTarget == altarBoy);
}

[HarmonyPatch]
public static class AltarBoyDamageSharingPatch
{
    static AltarBoyDamageSharingPatch()
    {
        MainFile.Logger.Info("AltarBoyDamageSharingPatch loaded.");
    }

    private static readonly AsyncLocal<AltarBoyDamageContext?> Current = new();

    internal static AltarBoyDamageContext? ActiveContext => Current.Value;

    internal static bool HasLivingAltarBoys(Creature pope)
        => pope.Pets.Any(pet => pet.Monster is AltarBoy && pet.IsAlive);

    private static MethodBase TargetMethod()
    {
        return AccessTools.Method(
            typeof(CreatureCmd),
            nameof(CreatureCmd.Damage),
            new[]
            {
                typeof(PlayerChoiceContext),
                typeof(IEnumerable<Creature>),
                typeof(decimal),
                typeof(ValueProp),
                typeof(Creature),
                typeof(CardModel),
                typeof(CardPlay)
            })!;
    }

    private static void Prefix(
        ref IEnumerable<Creature>? targets,
        Creature? dealer,
        out AltarBoyDamageContext? __state)
    {
        __state = null;

        if (Current.Value != null || targets == null || dealer == null)
            return;

        var targetList = targets.ToList();
        targets = targetList;

        // Enemy attacks target every player at once (one target in single
        // player, several in multiplayer). Set up a split for every Pope
        // in the list who is hit by an enemy and has a living Altar Boy.
        var context = new AltarBoyDamageContext();

        foreach (var target in targetList)
        {
            if (!target.IsPlayer || dealer.Side == target.Side)
                continue;

            if (!HasLivingAltarBoys(target))
                continue;

            if (context.GetShare(target) != null)
                continue;

            context.Popes.Add(new AltarBoyPopeShare { Pope = target });
        }

        if (context.Popes.Count == 0)
            return;

        Current.Value = context;
        __state = context;
    }

    private static void Postfix(
        PlayerChoiceContext choiceContext,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay,
        AltarBoyDamageContext? __state,
        ref Task<IEnumerable<DamageResult>> __result)
    {
        if (__state == null)
            return;

        __result = FinishDamageSharing(
            __result,
            __state,
            choiceContext,
            props,
            dealer,
            cardSource,
            cardPlay);

        // The game task and wrapper captured this context; keep it out of later caller damage actions.
        if (ReferenceEquals(Current.Value, __state))
            Current.Value = null;
    }

    private static async Task<IEnumerable<DamageResult>> FinishDamageSharing(
        Task<IEnumerable<DamageResult>> originalTask,
        AltarBoyDamageContext context,
        PlayerChoiceContext choiceContext,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        try
        {
            var results = (await originalTask).ToList();

            if (context.Popes.All(share => share.AdditionalHits.Count == 0))
                return results;

            context.IsRedirecting = true;

            foreach (var share in context.Popes)
            {
                // Damage the other Altar Boys couldn't absorb. The game only
                // forwards overflow for its own redirect target, so the
                // overflow from these extra hits is collected here.
                decimal overflowToPope = 0m;

                foreach (var hit in share.AdditionalHits)
                {
                    if (hit.Amount <= 0)
                        continue;

                    // Died in the meantime: his whole share goes to the Pope.
                    if (hit.Target.IsDead)
                    {
                        overflowToPope += hit.Amount;
                        continue;
                    }

                    var additionalResults = (await CreatureCmd.Damage(
                        choiceContext,
                        new[] { hit.Target },
                        hit.Amount,
                        props | ValueProp.Unblockable,
                        dealer,
                        cardSource,
                        cardPlay)).ToList();

                    overflowToPope += additionalResults
                        .Where(result => result.Receiver == hit.Target)
                        .Sum(result => result.OverkillDamage);

                    results.AddRange(additionalResults);
                }

                // The Pope's Block was already used up on the original hit,
                // so the overflow goes straight to his HP.
                if (overflowToPope > 0 && share.Pope.IsAlive)
                {
                    var popeResults = await CreatureCmd.Damage(
                        choiceContext,
                        new[] { share.Pope },
                        overflowToPope,
                        props | ValueProp.Unblockable,
                        dealer,
                        cardSource,
                        cardPlay);

                    results.AddRange(popeResults);
                }
            }

            return results;
        }
        finally
        {
            context.IsRedirecting = false;

            if (ReferenceEquals(Current.Value, context))
                Current.Value = null;
        }
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.ModifyUnblockedDamageTarget))]
internal static class AltarBoyDamageTargetPatch
{
    [HarmonyPrefix]
    private static bool Prefix(
        Creature originalTarget,
        decimal amount,
        ref Creature __result)
    {
        var context = AltarBoyDamageSharingPatch.ActiveContext;

        if (context == null ||
            context.IsRedirecting ||
            amount <= 0)
        {
            return true;
        }

        // Called once per target. Only split for a Pope set up in Prefix.
        var share = context.GetShare(originalTarget);

        if (share == null)
            return true;

        var altarBoys = share.Pope.Pets
            .Where(pet => pet.Monster is AltarBoy && pet.IsAlive)
            .ToList();

        if (altarBoys.Count == 0)
            return true;

        int totalDamage = (int)Math.Clamp(amount, 0m, 999999999m);

        if (totalDamage <= 0)
            return true;

        // Pets are kept in summon order (oldest first). A revived Altar Boy
        // keeps his original place, because the game never re-adds him.
        int count = altarBoys.Count;
        int baseDamage = totalDamage / count;
        int remainder = totalDamage % count;

        // Odd leftover points go to the most recently summoned boys first.
        // e.g. 5 dmg / 2 boys -> [2, 3]; 8 dmg / 3 boys -> [2, 3, 3]
        int ShareFor(int index) => baseDamage + (index >= count - remainder ? 1 : 0);

        // The newest boy always has the biggest share, so he takes the
        // vanilla hit. The game then forwards his overflow to the Pope.
        int newest = count - 1;
        share.FirstTarget = altarBoys[newest];
        share.FirstShare = ShareFor(newest);
        share.AdditionalHits.Clear();

        for (int i = 0; i < newest; i++)
        {
            int boyShare = ShareFor(i);

            if (boyShare > 0)
                share.AdditionalHits.Add((altarBoys[i], boyShare));
        }

        __result = altarBoys[newest];
        return false;
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.ModifyDamage))]
internal static class AltarBoyRedirectedModifyDamagePatch
{
    [HarmonyPrefix]
    private static bool Prefix(
        decimal damage,
        ref decimal __result,
        ref IEnumerable<AbstractModel> modifiers)
    {
        var context = AltarBoyDamageSharingPatch.ActiveContext;

        if (context?.IsRedirecting != true)
            return true;

        __result = Math.Max(0m, damage);
        modifiers = Array.Empty<AbstractModel>();
        return false;
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.ModifyHpLost))]
internal static class AltarBoyRedirectedHpLossPatch
{
    [HarmonyPrefix]
    private static bool Prefix(
        Creature target,
        ref decimal amount,
        HpLossHookPhase phases,
        ref decimal __result,
        ref IEnumerable<AbstractModel> modifiers)
    {
        var context = AltarBoyDamageSharingPatch.ActiveContext;

        if (context == null)
            return true;

        if (context.IsRedirecting && phases == HpLossHookPhase.BeforeOsty)
        {
            __result = amount;
            modifiers = Array.Empty<AbstractModel>();
            return false;
        }

        if (!context.IsRedirecting && phases == HpLossHookPhase.AfterOsty)
        {
            // The newest Altar Boy only takes his own share, not the full hit.
            var share = context.GetShareByFirstTarget(target);

            if (share != null)
                amount = share.FirstShare;
        }

        return true;
    }
}
