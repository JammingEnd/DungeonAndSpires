using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Basic;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Sorcerer;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;
using DungeonsAndSpires.DungeonsAndSpiresCode.Extensions;
using DungeonsAndSpires.DungeonsAndSpiresCode.Relics.Sorcerer;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Character;

public class SorcererCharacter : PlaceholderCharacterModel
{
    public const string CharacterId = "SorcererCharacter";

    public static readonly Color Color = new("ffffff");

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Feminine;
    public override int StartingHp => 65;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<ClubStrike>(),
        ModelDb.Card<ClubStrike>(),
        ModelDb.Card<ClubStrike>(),
        ModelDb.Card<ClubStrike>(),
        ModelDb.Card<ClubDefend>(),
        ModelDb.Card<ClubDefend>(),
        ModelDb.Card<ClubDefend>(),
        ModelDb.Card<Resistance>(),
        ModelDb.Card<Firebolt>(),
        ModelDb.Card<DragonsBreath>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<DraconicBloodlineRelic>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<SorcererCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<SorcererRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<SorcererPotionPool>();

    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets.
        These are just some of the simplest assets, given some placeholders to differentiate your character with.
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }

    public override int BaseOrbSlotCount => 2;

    public override string CustomIconTexturePath => "Sorcerer/character_icon_sorcerer.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "Sorcerer/char_select_sorcerer.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "Sorcerer/char_select_sorcerer_locked.png".CharacterUiPath();
    public override string CustomCharacterSelectBg => "Sorcerer/char_select_bg_sorcerer.tscn".CharacterUiPath();
    public override string CustomMapMarkerPath => "Sorcerer/map_marker_sorcerer.png".CharacterUiPath();
    public override string CustomEnergyCounterPath => "res://DungeonsAndSpires/Scenes/Core/DAS_energy_counter.tscn";
    public override string CustomVisualPath => "res://DungeonsAndSpires/Scenes/Sorcerer/sorcerer_visuals.tscn";
    public override string? CustomRestSiteAnimPath => "res://DungeonsAndSpires/Scenes/Sorcerer/sorcerer_rest_site.tscn";
    public override string CustomMerchantAnimPath => "res://DungeonsAndSpires/Scenes/Sorcerer/sorcerer_merchant.tscn";
}