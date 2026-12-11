using BaseLib.Abstracts;
using HolyPope.HolyPopeCode.Extensions;
using Godot;

namespace HolyPope.HolyPopeCode.Character;

public class HolyPopePotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => HolyPope.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}