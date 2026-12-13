using HolyPope.HolyPopeCode.Monsters;
using HolyPope.HolyPopeCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HolyPope.HolyPopeCode.Cards;

public class BloodyMary : HolyPopeCard
{
    private const int HpPerOffering = 3;

    public BloodyMary() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<UnholyPower>(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<UnholyPower>()];

    private IEnumerable<Creature> LivingAltarBoys =>
        Owner.Creature.Pets.Where(pet => pet.IsAlive && pet.Monster is AltarBoy);

    protected override bool IsPlayable => LivingAltarBoys.Sum(pet => pet.CurrentHp) >= HpPerOffering;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var sacrifices = LivingAltarBoys.ToArray();
        int offerings = sacrifices.Sum(pet => pet.CurrentHp) / HpPerOffering;
        if (offerings == 0) return;

        // Normal death keeps Altar Boy persistence and resurrection intact.
        await CreatureCmd.Kill(sacrifices);
        await PowerCmd.Apply<UnholyPower>(choiceContext, Owner.Creature,
            offerings * DynamicVars[nameof(UnholyPower)].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars[nameof(UnholyPower)].UpgradeValueBy(1);
}
