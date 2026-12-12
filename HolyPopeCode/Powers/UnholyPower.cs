using MegaCrit.Sts2.Core.Entities.Powers;

namespace HolyPope.HolyPopeCode.Powers;

public class UnholyPower : HolyPopePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}