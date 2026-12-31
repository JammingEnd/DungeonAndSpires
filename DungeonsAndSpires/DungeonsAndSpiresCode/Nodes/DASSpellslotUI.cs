using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using DungeonsAndSpires.DungeonsAndSpiresCode.SpellSlots;
using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.HoverTips;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Nodes;
public partial class DASSpellslotUI : Control
{
    private static readonly string[] RomanNumerals = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX" };

    private static readonly Color NormalColor = new(1f, 1f, 1f);
    private static readonly Color EmptyColor = new(1f, 0.2f, 0.2f);

    private const float RowHeight = 30f;

    private Player? _player;
    private readonly Dictionary<int, Label> _labels = new();
    private int? _hoveredLevel;

    /// <summary>Fired when a spell card is hovered (its level) or unhovered (null) in combat.</summary>
    public static event Action<int?>? SpellCardHovered;

    public static void SetHoveredSpellLevel(int? level) => SpellCardHovered?.Invoke(level);

    public void Initialize(Player player)
    {
        _player = player;

        var state = player.PlayerCombatState?.GetSpellslotsState();
        if (state == null)
        {
            return;
        }

        if (player.Character.CardPool is WarlockCardPool)
        {
            InitializeWarlock(player, state);
        }
        else
        {
            InitializeStandard(state);
        }

        var hoverTip = new HoverTip(
            new LocString("static_hover_tips", "DUNGEONSANDSPIRES-SPELLS.title"),
            new LocString("static_hover_tips", "DUNGEONSANDSPIRES-SPELLS.description"));
        this.MouseEntered += () =>
            NHoverTipSet.CreateAndShow(this, hoverTip)?.SetGlobalPosition(this.GlobalPosition + new Vector2(50f, -50f));
        this.MouseExited += () => NHoverTipSet.Remove(this);

        SpellCardHovered += OnSpellCardHovered;
    }

    private void InitializeStandard(SpellslotsState state)
    {
        float y = 0f;
        foreach (var (level, slot) in state.Spellslots.OrderByDescending(kv => kv.Key))
        {
            var label = new Label
            {
                Position = new Vector2(0f, y)
            };
            y += RowHeight;
            _labels[level] = label;
            AddChild(label);
            UpdateLabel(level, slot);
        }

        Size = new Vector2(80f, y);
        SpellslotsCmd.OnChanged += OnSpellslotsChanged;
    }

    private void InitializeWarlock(Player player, SpellslotsState state)
    {
        var slot = state.Spellslots[1];
        var label = new Label
        {
            Position = Vector2.Zero
        };
        _labels[1] = label;
        AddChild(label);
        UpdateWarlockLabel(player, slot);

        Size = new Vector2(80f, RowHeight);
        SpellslotsCmd.OnChanged += OnSpellslotsChanged;
        EmpowerPatronPower.OnChanged += OnEmpowerChanged;
    }

    private void UpdateLabel(int level, Spellslot slot)
    {
        if (!_labels.TryGetValue(level, out var label))
        {
            return;
        }

        string roman = level >= 1 && level <= RomanNumerals.Length ? RomanNumerals[level - 1] : level.ToString();
        string marker = _hoveredLevel == level ? "<<< " : "";
        label.Text = $"{roman} [{slot.GetCurrent()}] {marker}";
        label.Modulate = slot.GetCurrent() <= 0 ? EmptyColor : NormalColor;
    }

    private void UpdateWarlockLabel(Player player, Spellslot slot)
    {
        if (!_labels.TryGetValue(1, out var label))
        {
            return;
        }

        int level = player.Creature.GetPower<EmpowerPatronPower>()?.Amount ?? 1;
        string roman = level >= 1 && level <= RomanNumerals.Length ? RomanNumerals[level - 1] : level.ToString();
        string marker = _hoveredLevel != null ? "<<< " : "";
        label.Text = $"{roman} [{slot.GetCurrent()}]";
        label.Modulate = slot.GetCurrent() <= 0 ? EmptyColor : NormalColor;
    }

    private void OnSpellslotsChanged(Player player)
    {
        if (!GodotObject.IsInstanceValid(this))
        {
            SpellslotsCmd.OnChanged -= OnSpellslotsChanged;
            return;
        }

        if (_player == null || player != _player)
        {
            return;
        }

        var state = _player.PlayerCombatState?.GetSpellslotsState();
        if (state == null)
        {
            return;
        }

        foreach (var (level, slot) in state.Spellslots)
        {
            if (_player.Character.CardPool is WarlockCardPool)
            {
                UpdateWarlockLabel(_player, slot);
            }
            else
            {
                UpdateLabel(level, slot);
            }
        }
    }

    private void OnEmpowerChanged(Player player)
    {
        if (!GodotObject.IsInstanceValid(this))
        {
            EmpowerPatronPower.OnChanged -= OnEmpowerChanged;
            return;
        }

        if (_player == null || player != _player)
        {
            return;
        }

        var state = _player.PlayerCombatState?.GetSpellslotsState();
        if (state == null)
        {
            return;
        }

        UpdateWarlockLabel(_player, state.Spellslots[1]);
    }

    private void OnSpellCardHovered(int? level)
    {
        if (!GodotObject.IsInstanceValid(this))
        {
            SpellCardHovered -= OnSpellCardHovered;
            return;
        }

        _hoveredLevel = level;

        if (_player == null)
        {
            return;
        }

        var state = _player.PlayerCombatState?.GetSpellslotsState();
        if (state == null)
        {
            return;
        }

        foreach (var (lvl, slot) in state.Spellslots)
        {
            if (_player.Character.CardPool is WarlockCardPool)
            {
                UpdateWarlockLabel(_player, slot);
            }
            else
            {
                UpdateLabel(lvl, slot);
            }
        }
    }
}
