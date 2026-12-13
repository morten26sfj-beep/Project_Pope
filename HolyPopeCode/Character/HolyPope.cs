using BaseLib.Abstracts;
using BaseLib.Utils;
using BaseLib.Utils.NodeFactories;
using HolyPope.HolyPopeCode.Cards;
using HolyPope.HolyPopeCode.Extensions;
using HolyPope.HolyPopeCode.Relics;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace HolyPope.HolyPopeCode.Character;

public class HolyPope : PlaceholderCharacterModel
{
    public const string CharacterId = "HolyPope";

    public static readonly Color Color = new("ffffff");

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 55;

    // Use the custom PNG for the in-combat character visual.
    public override NCreatureVisuals? CreateCustomVisuals()
    {
        var visuals = NodeFactory<NCreatureVisuals>.CreateFromResource(
            "res://HolyPope/images/charui/HolyPope_small.png"
        );
        if (visuals?.GetNodeOrNull<Sprite2D>("Visuals") is { } sprite)
            sprite.FlipH = true;

        return visuals;
    }

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<HolyPopeStrike>(),
        ModelDb.Card<HolyPopeStrike>(),
        ModelDb.Card<HolyPopeStrike>(),
        ModelDb.Card<HolyPopeDefend>(),
        ModelDb.Card<HolyPopeDefend>(),
        ModelDb.Card<HolyPopeDefend>(),
        ModelDb.Card<HolyPopeDefend>(),
        ModelDb.Card<Prayer>(),
        ModelDb.Card<CallTheAltarBoy>(),
    ];

public override IReadOnlyList<RelicModel> StartingRelics =>
[
    ModelDb.Relic<HolyPopeBible>()
];

    public override CardPoolModel CardPool => ModelDb.CardPool<HolyPopeCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<HolyPopeRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<HolyPopePotionPool>();

    /*
     * PlaceholderCharacterModel supplies base-game assets for the other
     * character assets until they are overridden.
     */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }

    public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
public override string CustomCharacterSelectBg =>
    "res://HolyPope/images/scenes/char_select_bg_holy_pope.tscn";
    public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
}
