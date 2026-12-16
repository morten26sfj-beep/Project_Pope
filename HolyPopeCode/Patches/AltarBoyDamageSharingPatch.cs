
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


internal sealed class AltarBoyDamageContext
{
    public required Creature Pope { get; init; }

    public Creature? FirstTarget { get; set; }

    public decimal FirstShare { get; set; }

    public bool IsRedirecting { get; set; }

    public List<(Creature Target, decimal Amount)> AdditionalHits { get; } = new();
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

        if (targetList.Count != 1)
            return;

        Creature pope = targetList[0];

        if (!pope.IsPlayer || dealer.Side == pope.Side)
            return;

        if (!pope.Pets.Any(pet =>
                pet.Monster is AltarBoy && pet.IsAlive))
            return;

        var context = new AltarBoyDamageContext
        {
            Pope = pope
        };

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

            if (context.AdditionalHits.Count == 0)
                return results;

            context.IsRedirecting = true;

            // Damage the other Altar Boys absorb past their remaining HP.
            // The game only forwards overflow for the first (vanilla) target,
            // so the overflow from these extra hits is collected here.
            decimal overflowToPope = 0m;

            foreach (var hit in context.AdditionalHits)
            {
                if (hit.Amount <= 0)
                    continue;

                // Died in the meantime: their whole share goes to the Pope.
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

            // Pope's Block was already used up on the original hit,
            // so the overflow goes straight to his HP.
            if (overflowToPope > 0 && context.Pope.IsAlive)
            {
                var popeResults = await CreatureCmd.Damage(
                    choiceContext,
                    new[] { context.Pope },
                    overflowToPope,
                    props | ValueProp.Unblockable,
                    dealer,
                    cardSource,
                    cardPlay);

                results.AddRange(popeResults);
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
            originalTarget != context.Pope ||
            amount <= 0)
        {
            return true;
        }

        var altarBoys = context.Pope.Pets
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
        context.FirstTarget = altarBoys[newest];
        context.FirstShare = ShareFor(newest);

        for (int i = 0; i < newest; i++)
        {
            int share = ShareFor(i);

            if (share > 0)
                context.AdditionalHits.Add((altarBoys[i], share));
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

        if (!context.IsRedirecting &&
            phases == HpLossHookPhase.AfterOsty &&
            ReferenceEquals(target, context.FirstTarget))
        {
            amount = context.FirstShare;
        }

        return true;
    }
}
