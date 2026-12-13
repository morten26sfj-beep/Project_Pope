using HolyPope.HolyPopeCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace HolyPope.HolyPopeCode.Cards;

public class CallTheCongregation : HolyPopeCard
{
    public CallTheCongregation() : base(1, CardType.Skill, CardRarity.Ancient, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<HolyPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int called = 0;
        while (called < CallTheAltarBoy.MaxAltarBoys &&
               await CallTheAltarBoy.SummonOrRevive(choiceContext, Owner))
            called++;

        if (called > 0)
            await PowerCmd.Apply<HolyPower>(choiceContext, Owner.Creature, called, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
