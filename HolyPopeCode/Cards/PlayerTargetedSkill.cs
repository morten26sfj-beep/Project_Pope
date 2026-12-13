using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace HolyPope.HolyPopeCode.Cards;

public abstract class PlayerTargetedSkill(int cost, CardRarity rarity)
    : HolyPopeCard(cost, CardType.Skill, rarity, TargetType.Self)
{
    // AnyAlly opens the card targeting UI. The targeting patch also allows the caster.
    public override TargetType TargetType =>
        CombatState?.PlayerCreatures.Any(c => c.IsAlive && c != Owner.Creature) == true
            ? TargetType.AnyAlly
            : TargetType.Self;

    protected Creature? GetRecipient(CardPlay cardPlay)
    {
        var caster = Owner.Creature;
        var target = cardPlay.Target ?? (TargetType == TargetType.Self ? caster : null);
        return target is { IsPlayer: true, IsAlive: true } && target.Side == caster.Side ? target : null;
    }
}
