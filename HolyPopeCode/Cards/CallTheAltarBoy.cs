
using BaseLib.Abstracts;
using HolyPope.HolyPopeCode.Monsters;
using HolyPope.HolyPopeCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace HolyPope.HolyPopeCode.Cards;

public class CallTheAltarBoy : HolyPopeCard, ITranscendenceCard
{
    public CallTheAltarBoy()
        : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
    }

    public CardModel GetTranscendenceTransformedCard()
        => ModelDb.Card<CallTheCongregation>();

    internal const int MaxAltarBoys = 3;

    private int SummonAmount => IsUpgraded ? 2 : 1;

    protected override Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
        => SummonOrRevive(choiceContext, Owner, SummonAmount);

    internal static async Task<bool> SummonOrRevive(
        PlayerChoiceContext choiceContext,
        Player owner,
        int summonAmount = 1)
    {
        var altarBoys = owner.Creature.Pets
            .Where(pet => pet.Monster is AltarBoy)
            .ToList();

        for (int i = 0; i < summonAmount; i++)
        {
            // Revive the first dead Altar Boy.
            var deadAltarBoy = altarBoys.FirstOrDefault(pet => pet.IsDead);

            if (deadAltarBoy != null)
            {
                owner.PlayerCombatState?.AddPetInternal(deadAltarBoy);

                await CreatureCmd.Heal(
                    deadAltarBoy,
                    deadAltarBoy.MaxHp
                );

                continue;
            }

            // Maximum of three Altar Boys in total.
            if (altarBoys.Count >= MaxAltarBoys)
                break;

            // Summon a new Altar Boy.
            var newAltarBoy = await PlayerCmd.AddPet<AltarBoy>(owner);

            altarBoys.Add(newAltarBoy);

            await PowerCmd.Apply<AltarBoyPersistencePower>(
                choiceContext,
                newAltarBoy,
                1m,
                null,
                null
            );
        }

        return true;
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
