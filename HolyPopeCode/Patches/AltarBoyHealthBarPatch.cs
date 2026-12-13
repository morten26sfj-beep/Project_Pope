
using HarmonyLib;
using HolyPope.HolyPopeCode.Monsters;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace HolyPope.HolyPopeCode.Patches;

[HarmonyPatch(typeof(NCreature), nameof(NCreature.ToggleIsInteractable))]
public static class AltarBoyHealthBarPatch
{
    [HarmonyPostfix]
    public static void Postfix(NCreature __instance, bool on)
    {
        if (on)
            return;

        if (__instance.Entity.Monster is not AltarBoy)
            return;

        if (__instance.Entity.PetOwner == null)
            return;

        if (!LocalContext.IsMe(__instance.Entity.PetOwner))
            return;

        __instance.GetNode<NCreatureStateDisplay>("%HealthBar").Show();
    }
}
