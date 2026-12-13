using HolyPope.HolyPopeCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace HolyPope.HolyPopeCode.Relics;

public class LambsHead : HolyPopeRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<UnholyPower>()];

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext,
        CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !Owner.Creature.IsAlive || !participants.Contains(Owner.Creature))
            return;

        Flash();
        await PowerCmd.Apply<UnholyPower>(choiceContext, Owner.Creature, 1, Owner.Creature, null);
    }
}
