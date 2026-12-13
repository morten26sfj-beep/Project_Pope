using HolyPope.HolyPopeCode.Monsters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace HolyPope.HolyPopeCode.Powers;

public sealed class ConfessionPower : HolyPopePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext,
        PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power != this || amount <= 0) return;

        foreach (var pet in Owner.Pets.Where(p => p.Monster is AltarBoy).ToArray())
            await GrantMaxHp(pet, amount);
    }

    public override async Task AfterCreatureAddedToCombat(Creature creature)
    {
        if (creature.Monster is AltarBoy && creature.PetOwner == Owner.Player)
            await GrantMaxHp(creature, Amount);
    }

    private static async Task GrantMaxHp(Creature pet, decimal bonus)
    {
        // GainMaxHp also heals. Defeated pets keep the bonus without being resurrected.
        if (pet.IsAlive)
            await CreatureCmd.GainMaxHp(pet, bonus);
        else
            await CreatureCmd.SetMaxHp(pet, pet.MaxHp + bonus);
    }
}
