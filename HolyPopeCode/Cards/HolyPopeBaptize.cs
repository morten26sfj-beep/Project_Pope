using HolyPope.HolyPopeCode.Extensions;
using HolyPope.HolyPopeCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace HolyPope.HolyPopeCode.Cards;

public class Baptize : PlayerTargetedSkill
{
    private const int HolyPerBuff = 2;

    public Baptize() : base(0, CardRarity.Uncommon)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override bool IsPlayable =>
        Owner.Creature.GetPower<HolyPower>()?.Amount >= HolyPerBuff;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var caster = Owner.Creature;
        if (GetRecipient(cardPlay) is not { } recipient || !IsPlayable)
            return;

        int offered = await OfferHelper.OfferAll<HolyPower>(choiceContext, caster);
        int buff = offered / HolyPerBuff;
        if (buff == 0) return;

        await PowerCmd.Apply<StrengthPower>(choiceContext, recipient, buff, caster, this);
        await PowerCmd.Apply<DexterityPower>(choiceContext, recipient, buff, caster, this);
    }

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Exhaust);
}
