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
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Combat;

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

    public virtual Color _orbColor => new Color(0.5f, 0f, 0.65f);
    
    public override Node2D? CreateCustomSprite()
    {
        var container = new Node2D();
        // back layer: dark orb (green tint)
        string darkPath = SceneHelper.GetScenePath("orbs/orb_visuals/dark_orb");
        Node2D dark = PreloadManager.Cache.GetScene(darkPath)
            .Instantiate<Node2D>(PackedScene.GenEditState.Disabled);
        new MegaSprite(dark.GetNode("SpineSkeleton"))
            .GetAnimationState().SetAnimation("idle_loop");
        dark.Modulate = _orbColor;
        dark.Scale = new Vector2(1.1f, 1.1f);
        container.AddChild(dark);
        // front layer: glass orb (bright green core)
        string glassPath = SceneHelper.GetScenePath("orbs/orb_visuals/glass_orb");
        Node2D glass = PreloadManager.Cache.GetScene(glassPath)
            .Instantiate<Node2D>(PackedScene.GenEditState.Disabled);
        new MegaSprite(glass.GetNode("SpineSkeleton"))
            .GetAnimationState().SetAnimation("idle_loop");
        glass.Modulate = new Color(_orbColor.R, _orbColor.G, _orbColor.B, 0.5f);
        container.AddChild(glass);

        // Duplicate the passive-value label to show the concentration duration.
        // Runs once the sprite is in the tree (parent = VisualContainer, grandparent = Orb root).
        container.TreeEntered += () =>
        {
            var orb = container.GetParent()?.GetParent();
            var passive = orb?.GetNode<MegaLabel>("LabelContainer/PassiveAmount");
            if (orb == null || passive == null)
            {
                return;
            }
            var label = passive.Duplicate() as MegaLabel;
            if (label == null)
            {
                return;
            }
            orb.AddChild(label);
            label.GlobalPosition = passive.GlobalPosition + new Vector2(-38, 24);
            _durationLabel = label;
            _durationLabel.Text = $"{_duration}";
        };

        return container;
    }
    
    public override decimal PassiveVal => GetPassiveValCalculated();
    public override decimal EvokeVal => GetEvokeValCalculated();
    protected int PassiveValue { get; private set; }
    protected int EvokeValue { get; private set; }

    private int _duration;
    public int Duration
    {
        get => _duration;
    }
    public void ModifyDuration(int addedDuration)
    { 
        _duration += addedDuration;
        UpdateLabel();
    }
    public void SetDuration(int  newDuration)
    {
        _duration = newDuration;
        UpdateLabel();
    }

    private bool _usesPotency;

    private MegaLabel? _durationLabel;

    private void UpdateLabel()
    {
        _durationLabel.Text = _duration.ToString();
    }

    public async Task SetValue(SpellCard card, int duration, decimal passive, int evoke, bool usesPotency = true)
    {
        _assignedCard = card;
        var nCard = NCard.FindOnTable(card);
        await CardPileCmd.RemoveFromCombat(card, true);
        nCard?.QueueFreeSafely();

        _duration = duration;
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
        await CardPileCmd.Add(_assignedCard, PileType.Discard);
        CardCmd.Preview(_assignedCard, 0.3f);
        await SpellOrbHooks.OnChanged(CombatState, playerChoiceContext, this);
        return enemies;
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard(_assignedCard)
    ];

    public override async Task AfterPlayerTurnStartLate(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner == player)
        {
            this._duration--;
            if(_durationLabel != null)
                _durationLabel.Text = $"{_duration}";
            if (Duration <= 0)
            {
                await OrbCmd.Evoke(choiceContext, player, this);
            }
        }
    }
}