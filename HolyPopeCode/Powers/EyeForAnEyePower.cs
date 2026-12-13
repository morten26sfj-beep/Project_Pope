using HolyPope.HolyPopeCode.Monsters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace HolyPope.HolyPopeCode.Powers;

public sealed class EyeForAnEyePower : HolyPopePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command.Attacker is not { Side: CombatSide.Enemy, IsHittable: true } attacker)
            return;

        // The completed attack includes lethal and redirected hits. Overkill is tracked separately.
        decimal hpLost = command.Results.SelectMany(hit => hit)
            .Where(result => result.Receiver.Monster is AltarBoy && result.Receiver.PetOwner == Owner.Player)
            .Sum(result => (decimal)result.UnblockedDamage);
        if (hpLost <= 0) return;

        Flash();
        await CreatureCmd.Damage(choiceContext, attacker, hpLost * Amount,
            ValueProp.Unpowered | ValueProp.SkipHurtAnim, Owner, null, null);
    }
}
