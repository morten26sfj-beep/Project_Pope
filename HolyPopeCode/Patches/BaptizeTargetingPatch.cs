using Godot;
using HarmonyLib;
using HolyPope.HolyPopeCode.Cards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace HolyPope.HolyPopeCode.Patches;

[HarmonyPatch]
internal static class BaptizeTargetingPatch
{
    private static Control? pendingCasterHitbox;

    // Keep AnyAlly for card play, but let the targeting arrow select any living player.
    [HarmonyPrefix]
    [HarmonyPatch(typeof(NTargetManager), nameof(NTargetManager.StartTargeting),
        [typeof(TargetType), typeof(Control), typeof(TargetMode), typeof(Func<bool>), typeof(Func<Node, bool>)])]
    private static void AllowCaster(ref TargetType validTargetsType, Control control, TargetMode startingMode)
    {
        pendingCasterHitbox = null;
        if (validTargetsType != TargetType.AnyAlly || control is not NCard { Model: PlayerTargetedSkill card })
            return;

        validTargetsType = TargetType.AnyPlayer;
        if (startingMode == TargetMode.Controller)
            pendingCasterHitbox = NCombatRoom.Instance?.GetCreatureNode(card.Owner.Creature)?.Hitbox;
    }

    // Controller play builds its own ally-only list immediately after StartTargeting.
    [HarmonyPrefix]
    [HarmonyPatch(typeof(NCombatRoom), nameof(NCombatRoom.RestrictControllerNavigation),
        [typeof(IEnumerable<Control>)])]
    private static void IncludeCaster(ref IEnumerable<Control> whitelist)
    {
        if (pendingCasterHitbox is not { } hitbox) return;
        pendingCasterHitbox = null;
        whitelist = whitelist.Append(hitbox);
    }
}
