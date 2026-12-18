using System.Text.RegularExpressions;
using BaseLib.Abstracts;
using DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration;

public abstract class SpellOrbModel : CustomOrbModel
{
    private static readonly Regex SnakeRegex = new("([a-z0-9])([A-Z])");
    private string SpellName() => SnakeRegex.Replace(GetType().Name, "$1_$2").ToLowerInvariant();
    public override string? CustomIconPath => $"res://DungeonsAndSpires/images/orbs/{SpellName()}.png";

    // Reuse Dark Orb sounds - practical use of overrides
    public override string? CustomPassiveSfx => "event:/sfx/characters/defect/defect_dark_passive";
    public override string? CustomEvokeSfx => "event:/sfx/characters/defect/defect_dark_evoke";
    public override string? CustomChannelSfx => "event:/sfx/characters/defect/defect_dark_channel";
    
    public override Node2D? CreateCustomSprite()
    {
        var container = new Node2D();
        // back layer: dark orb (green tint)
        string darkPath = SceneHelper.GetScenePath("orbs/orb_visuals/dark_orb");
        Node2D dark = PreloadManager.Cache.GetScene(darkPath)
            .Instantiate<Node2D>(PackedScene.GenEditState.Disabled);
        new MegaSprite(dark.GetNode("SpineSkeleton"))
            .GetAnimationState().SetAnimation("idle_loop");
        dark.Modulate = new Color(0.5f, 0f, 0.7f, 1.0f);
        dark.Scale = new Vector2(1.1f, 1.1f);
        container.AddChild(dark);
        // front layer: glass orb (bright green core)
        string glassPath = SceneHelper.GetScenePath("orbs/orb_visuals/glass_orb");
        Node2D glass = PreloadManager.Cache.GetScene(glassPath)
            .Instantiate<Node2D>(PackedScene.GenEditState.Disabled);
        new MegaSprite(glass.GetNode("SpineSkeleton"))
            .GetAnimationState().SetAnimation("idle_loop");
        glass.Modulate = new Color(0.5f, 0f, 0.7f, 0.5f);
        container.AddChild(glass);
        return container;
    }
    
    public override decimal PassiveVal => GetPassiveValCalculated();
    public override decimal EvokeVal => GetEvokeValCalculated();
    protected int PassiveValue { get; private set; }
    protected int EvokeValue { get; private set; }

    private bool _usesPotency;
    public async Task SetValue(SpellCard card, decimal passive, int evoke, bool usesPotency = true)
    {
        _assignedCard = card;
        await CardPileCmd.RemoveFromCombat(card, true);
        
        PassiveValue = (int)passive;
        EvokeValue = evoke;
        _usesPotency = usesPotency;
    }
    
    protected decimal GetPassiveValCalculated() => _usesPotency ? Owner.PlayerCombatState.GetPotency() + PassiveValue : PassiveValue;
    
    protected decimal GetEvokeValCalculated() => _usesPotency ? Owner.PlayerCombatState.GetPotency() + PassiveValue : PassiveValue;
    
    protected CardModel _assignedCard;
    
    public CardModel AssignedCard
    {
        get => _assignedCard;
    }
    public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext playerChoiceContext)
    {
        var enemies = CombatState.GetOpponentsOf(Owner.Creature);
        _assignedCard.HasBeenRemovedFromState = false;
        await CardPileCmd.Add(_assignedCard, PileType.Draw);
        CardCmd.Preview(_assignedCard, 0.3f);
        return enemies;
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard(_assignedCard)
    ];
}