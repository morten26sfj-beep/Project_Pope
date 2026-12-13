using HolyPope.HolyPopeCode.Monsters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace HolyPope.HolyPopeCode.Cards;

public class TouchOfSin : HolyPopeCard
{
    public TouchOfSin() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override bool IsPlayable =>
        Owner.Creature.Pets.Any(pet => pet.IsAlive && pet.Monster is AltarBoy);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("PetDamage", 5m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is not { } target) return;

        // Use the pet as dealer so retaliation hits the attacking Altar Boy.
        foreach (var pet in Owner.Creature.Pets.ToArray())
        {
            if (!target.IsHittable) break;
            if (pet.Monster is not AltarBoy || !pet.IsAlive) continue;

            await CreatureCmd.Damage(choiceContext, target, DynamicVars["PetDamage"].BaseValue,
                ValueProp.Move, pet, this, cardPlay);
        }
    }

    protected override void OnUpgrade() => DynamicVars["PetDamage"].UpgradeValueBy(2);
}
