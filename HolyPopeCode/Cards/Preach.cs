using HolyPope.HolyPopeCode.Monsters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace HolyPope.HolyPopeCode.Cards;

public class Preach : HolyPopeCard
{
    public Preach() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(2), new PowerVar<DrawCardsNextTurnPower>(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        bool earnsBonus = Owner.Creature.Pets.Count(p => p.IsAlive && p.Monster is AltarBoy) >= 2;
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
        if (earnsBonus)
            await PowerCmd.Apply<DrawCardsNextTurnPower>(choiceContext, Owner.Creature,
                DynamicVars[nameof(DrawCardsNextTurnPower)].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars[nameof(DrawCardsNextTurnPower)].UpgradeValueBy(1);
}
