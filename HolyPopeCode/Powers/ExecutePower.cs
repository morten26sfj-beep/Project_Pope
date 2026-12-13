using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace HolyPope.HolyPopeCode.Powers;

public sealed class ExecutePower : HolyPopePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private bool CanExecute(Creature target) =>
        target.Side == CombatSide.Enemy && target.CombatState == CombatState &&
        target.IsHittable && target.CurrentHp * 100m < target.MaxHp * (decimal)Amount;

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext,
        PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power != this || amount <= 0) return;

        // Resolve all qualifying enemies together through the game's normal death hooks.
        var targets = CombatState.Enemies.Where(CanExecute).ToArray();
        if (targets.Length > 0)
            await CreatureCmd.Kill(targets);
    }

    public override async Task AfterDamageReceivedLate(PlayerChoiceContext choiceContext,
        Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        // Bleed has no dealer, and allies' hits count just like the Pope's.
        if (result.UnblockedDamage > 0 && CanExecute(target))
            await CreatureCmd.Kill(target);
    }
}
