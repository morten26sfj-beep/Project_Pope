using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace HolyPope.HolyPopeCode.Powers;

public sealed class SanctuaryPower : HolyPopePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner || Owner.IsDead) return;

        var allies = CombatState.Players.SelectMany(p => p.Creature.Pets.Prepend(p.Creature)).ToArray();
        foreach (var ally in allies)
        {
            if (ally.IsAlive && ally.CurrentHp < ally.MaxHp)
                await CreatureCmd.Heal(ally, Amount);
        }
    }
}
