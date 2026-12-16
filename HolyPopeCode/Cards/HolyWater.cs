
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using HolyPope.HolyPopeCode.Powers;

namespace HolyPope.HolyPopeCode.Cards;

public class HolyWater : HolyPopeCard
{
    public HolyWater() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.RandomEnemy)
    {
    }

    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(3, ValueProp.Move),
        new PowerVar<HolyPower>(1)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int hits = ResolveEnergyXValue();

        if (hits <= 0)
            return;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .WithHitCount(hits)
            .TargetingRandomOpponents(CombatState!)
            .Execute(choiceContext);
    }

    // Gain Holy Power for each hit that actually deals damage past Block.
    public override async Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature? dealer,
        DamageResult result,
        ValueProp props,
        Creature target,
        CardModel? cardSource)
    {
        if (cardSource != this || result.UnblockedDamage <= 0)
            return;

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
        DynamicVars.Damage.UpgradeValueBy(2); // 3 -> 5
    }
}
