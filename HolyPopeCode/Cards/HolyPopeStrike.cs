using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace HolyPope.HolyPopeCode.Cards;

public class HolyPopeStrike : HolyPopeCard
{
    public HolyPopeStrike() : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move)];

    public override IEnumerable<CardTag> Tags => [CardTag.Strike];

protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
{
    if (cardPlay.Target is not { } target)
        return;

    await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
        .FromCard(this, cardPlay)
        .Targeting(target)
        .Execute(choiceContext);
}

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3); // 6 -> 9
    }
}