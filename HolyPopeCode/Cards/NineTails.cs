
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using HolyPope.HolyPopeCode.Powers;

namespace HolyPope.HolyPopeCode.Cards;

public class NineTails : HolyPopeCard
{
    public NineTails() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(7, ValueProp.Move),
        new DamageVar("SelfDamage", 2, ValueProp.Move),
        new PowerVar<HolyPower>(1)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is not { } target)
            return;

        // Deal damage to the enemy.
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);

        // Deal damage to yourself.
        await DamageCmd.Attack(DynamicVars["SelfDamage"].BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(Owner.Creature)
            .Execute(choiceContext);

        // Gain Holy Power.
        await PowerCmd.Apply<HolyPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars[nameof(HolyPower)].BaseValue,
            Owner.Creature,
            this
        );
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars["SelfDamage"].UpgradeValueBy(1);
        DynamicVars[nameof(HolyPower)].UpgradeValueBy(1);
    }
}
