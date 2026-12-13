using HolyPope.HolyPopeCode.Extensions;
using HolyPope.HolyPopeCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HolyPope.HolyPopeCode.Cards;

public class Tithe : HolyPopeCard
{
    public Tithe() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override bool IsPlayable => Owner.Creature.GetPowerAmount<HolyPower>() > 0;
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [EnergyHoverTip, HoverTipFactory.FromPower<HolyPower>(), HoverTipFactory.FromPower<UnholyPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new EnergyVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await OfferHelper.TryOffer<HolyPower>(choiceContext, Owner.Creature, 1)) return;

        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
        await PowerCmd.Apply<UnholyPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars.Energy.UpgradeValueBy(1);
}
