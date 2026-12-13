
using HolyPope.HolyPopeCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace HolyPope.HolyPopeCode.Cards;

public class Smite : HolyPopeCard
{
    public Smite() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(7),
        new ExtraDamageVar(1),
        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier((card, target) =>
                card.Owner.Creature.GetPower<HolyPower>()?.Amount ?? 0)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Target is not { } target)
            return;

        var damageVar = DynamicVars["CalculatedDamage"] as CalculatedDamageVar;

        if (damageVar is null)
            throw new InvalidOperationException("Smite's calculated damage variable was not found.");

        damageVar.Calculate(target);

        await DamageCmd.Attack(damageVar)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ExtraDamage"].UpgradeValueBy(1);
    }
}
