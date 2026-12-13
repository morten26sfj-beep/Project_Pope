using HolyPope.HolyPopeCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace HolyPope.HolyPopeCode.Relics;

public class CrownOfThorns : HolyPopeRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<BleedPower>()];

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command.Attacker != Owner.Creature) return;

        var enemies = command.Results.SelectMany(hit => hit)
            .Select(result => result.Receiver)
            .Where(target => target.Side == CombatSide.Enemy && target.IsAlive)
            .Distinct().ToArray();
        if (enemies.Length == 0) return;

        Flash();
        foreach (var enemy in enemies)
            await PowerCmd.Apply<BleedPower>(choiceContext, enemy, 1, Owner.Creature, null);
    }
}
