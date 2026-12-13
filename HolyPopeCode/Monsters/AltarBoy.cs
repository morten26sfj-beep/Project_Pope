using BaseLib.Abstracts;

namespace HolyPope.HolyPopeCode.Monsters;

public class AltarBoy : CustomPetModel
{
    public AltarBoy() : base(false)
    {
    }

    public override int MinInitialHp => 5;
    public override int MaxInitialHp => 5;

    public override string? CustomVisualPath =>
        "res://scenes/creature_visuals/holypope-altar_boy.tscn";
}