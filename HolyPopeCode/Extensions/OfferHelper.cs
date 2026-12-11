using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace HolyPope.HolyPopeCode.Extensions;

public static class OfferHelper
{
    /// Offers exactly `amount` stacks. Returns false (and does nothing) if the creature doesn't have enough.
    public static async Task<bool> TryOffer<T>(PlayerChoiceContext ctx, Creature owner, int amount) where T : PowerModel
    {
        var power = owner.GetPower<T>();
        if (power == null || power.Amount < amount) return false;

        await PowerCmd.ModifyAmount(ctx, power, -amount, null, null);
        return true;
    }

    /// Offers every stack. Returns how many were offered (0 if none).
    public static async Task<int> OfferAll<T>(PlayerChoiceContext ctx, Creature owner) where T : PowerModel
    {
        var power = owner.GetPower<T>();
        if (power == null || power.Amount <= 0) return 0;

        int offered = power.Amount;
        await PowerCmd.ModifyAmount(ctx, power, -offered, null, null);
        return offered;
    }
}