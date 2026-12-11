using HolyPope.HolyPopeCode.Extensions;
using HolyPope.HolyPopeCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace HolyPope.HolyPopeCode.Cards;

public class Baptize : HolyPopeCard
{
    public Baptize() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // Offer all Holy. Does nothing if the player has none.
        int holy = await OfferHelper.OfferAll<HolyPower>(choiceContext, Owner.Creature);
        if (holy <= 0) return;

        // 1 Strength + 1 Dexterity per 2 Holy offered (integer division).
        decimal buff = holy / 2;
        if (buff <= 0) return;

        // TEMPORARY: applies to the player who played the card.
        // Next step: loop over the OTHER players instead (needs the combat/player API).
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, buff, Owner.Creature, this);
        await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, buff, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        // Original design: upgrade removes Exhaust. Needs the keyword API, see below.
    }
}