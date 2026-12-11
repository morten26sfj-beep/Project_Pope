using BaseLib.Abstracts;
using BaseLib.Extensions;
using HolyPope.HolyPopeCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace HolyPope.HolyPopeCode.Powers;

/// <summary>
/// This is the base class for your mod's powers, which is set up to load the power's images from your mod's resources.
/// </summary>
public abstract class HolyPopePower : CustomPowerModel
{
    //Loads from HolyPope/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();

    /// <summary>
    /// Whether this power is a buff or debuff.
    /// </summary>
    public abstract override PowerType Type { get; }

    /// <summary>
    /// How this power stacks if reapplied. Counter is the most common type.
    /// </summary>
    public abstract override PowerStackType StackType { get; }
}