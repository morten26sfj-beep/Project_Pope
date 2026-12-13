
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
        : base(2, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
    }

    public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<CallTheCongregation>();

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => SummonOrRevive(choiceContext, Owner);

    internal const int MaxAltarBoys = 3;

    internal static async Task<bool> SummonOrRevive(PlayerChoiceContext choiceContext, Player owner)
    {
        var altarBoys = owner.Creature.Pets
            .Where(pet => pet.Monster is AltarBoy)
            .ToList();

        // Revive the first dead Altar Boy.
        var deadAltarBoy = altarBoys.FirstOrDefault(pet => pet.IsDead);

        if (deadAltarBoy != null)
        {
            owner.PlayerCombatState?.AddPetInternal(deadAltarBoy);
            await CreatureCmd.Heal(deadAltarBoy, deadAltarBoy.MaxHp);
            return deadAltarBoy.IsAlive;
        }

        // Maximum of three Altar Boys in total.
        if (altarBoys.Count >= MaxAltarBoys)
            return false;

        // No dead Altar Boys: summon a new one.
        var newAltarBoy = await PlayerCmd.AddPet<AltarBoy>(owner);

        await PowerCmd.Apply<AltarBoyPersistencePower>(
            choiceContext,
            newAltarBoy,
            1m,
            null,
            null
        );
        return newAltarBoy.IsAlive;
    }
}
