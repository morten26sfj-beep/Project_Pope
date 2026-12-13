
using System.Linq;
using HolyPope.HolyPopeCode.Monsters;
using HolyPope.HolyPopeCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace HolyPope.HolyPopeCode.Cards;

public class CallTheAltarBoy : HolyPopeCard
{
    public CallTheAltarBoy()
        : base(2, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var altarBoys = Owner.Creature.Pets
            .Where(pet => pet.Monster is AltarBoy)
            .ToList();

        // Revive the first dead Altar Boy.
        var deadAltarBoy = altarBoys.FirstOrDefault(pet => pet.IsDead);

        if (deadAltarBoy != null)
        {
            Owner.PlayerCombatState?.AddPetInternal(deadAltarBoy);
            await CreatureCmd.Heal(deadAltarBoy, deadAltarBoy.MaxHp);
            return;
        }

        // Maximum of three Altar Boys in total.
        if (altarBoys.Count >= 3)
            return;

        // No dead Altar Boys: summon a new one.
        var newAltarBoy = await PlayerCmd.AddPet<AltarBoy>(Owner);

        await PowerCmd.Apply<AltarBoyPersistencePower>(
            choiceContext,
            newAltarBoy,
            1m,
            null,
            null
        );
    }
}
