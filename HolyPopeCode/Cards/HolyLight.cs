using HolyPope.HolyPopeCode.Extensions;
using HolyPope.HolyPopeCode.Monsters;
using HolyPope.HolyPopeCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HolyPope.HolyPopeCode.Cards;

public class HolyLight : PlayerTargetedSkill
{
    public HolyLight() : base(1, CardRarity.Rare)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("BaseHeal", 1m)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<HolyPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (GetRecipient(cardPlay) is not { } recipient) return;

        int offered = await OfferHelper.OfferAll<HolyPower>(choiceContext, Owner.Creature);
        decimal healing = DynamicVars["BaseHeal"].BaseValue + offered / 2;
        await CreatureCmd.Heal(recipient, healing);
        foreach (var pet in recipient.Pets.ToArray())
        {
            if (pet.IsAlive && pet.Monster is AltarBoy)
                await CreatureCmd.Heal(pet, healing);
        }
    }

    protected override void OnUpgrade() => DynamicVars["BaseHeal"].UpgradeValueBy(2);
}
