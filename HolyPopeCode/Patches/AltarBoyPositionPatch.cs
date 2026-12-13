
using System.Linq;
using HarmonyLib;
using HolyPope.HolyPopeCode.Monsters;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Godot;

namespace HolyPope.HolyPopeCode.Patches;

[HarmonyPatch(typeof(NCombatRoom), nameof(NCombatRoom.AddCreature))]
public static class AltarBoyPositionPatch
{
    [HarmonyPostfix]
    public static void Postfix(NCombatRoom __instance, Creature creature)
    {
        if (creature.PetOwner == null)
            return;

        if (creature.Monster is not AltarBoy)
            return;

        var pope = creature.PetOwner.Creature;
        var popeNode = __instance.GetCreatureNode(pope);

        if (popeNode == null)
            return;

        var altarBoys = pope.Pets
            .Where(pet => pet.Monster is AltarBoy && pet.IsAlive)
            .Take(3)
            .ToList();

        // Fixed positions in summon order:
        // First: bottom, near the red mark.
        // Second: top.
        // Third: middle.

        Vector2[] positions =
        {
            new Vector2(200f, 30f),
            new Vector2(380f, -180f),
            new Vector2(480f, 0f)
        };

        for (int i = 0; i < altarBoys.Count; i++)
        {
            var altarBoyNode =
                __instance.GetCreatureNode(altarBoys[i]);

            if (altarBoyNode == null)
                continue;

            altarBoyNode.Position = popeNode.Position + positions[i];
        }
    }
}
