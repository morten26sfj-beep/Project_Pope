using HolyPope.HolyPopeCode.Extensions;
using HolyPope.HolyPopeCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace HolyPope.HolyPopeCode.Cards;

public class RitualDagger : HolyPopeCard
{
    private const int UnholyCost = 1;

    public RitualDagger() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override bool IsPlayable =>
        Owner.Creature.GetPower<UnholyPower>()?.Amount >= UnholyCost;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(10, ValueProp.Move),
        new PowerVar<BleedPower>(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<UnholyPower>(),
        HoverTipFactory.FromPower<BleedPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is not { IsAlive: true } target ||
            !await OfferHelper.TryOffer<UnholyPower>(choiceContext, Owner.Creature, UnholyCost))
            return;

        int hits = IsUpgraded ? 2 : 1;
        for (int i = 0; i < hits && target.IsAlive && Owner.Creature.IsAlive; i++)
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(target)
                .Execute(choiceContext);

            if (target.IsAlive)
                await PowerCmd.Apply<BleedPower>(choiceContext, target,
                    DynamicVars[nameof(BleedPower)].BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(-6);
}
