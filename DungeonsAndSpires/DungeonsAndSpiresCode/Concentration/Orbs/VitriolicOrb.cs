using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;

public class VitriolicOrb : SpellOrbModel
{
    public override Color DarkenedColor { get; }

    public override async Task BeforeTurnEndOrbTrigger(PlayerChoiceContext choiceContext) =>
        await Passive(choiceContext, null);

    public override Color _orbColor => new Color(0.3f, 0.83f, 0.1f);

    public override async Task Passive(PlayerChoiceContext choiceContext, Creature? target)
    {
        var enemies = CombatState.GetOpponentsOf(Owner.Creature)
            .Where(e => e.IsHittable).ToList();
        foreach (var enemy in enemies)
        {
            var reverb = enemy.GetPower<Reverberation>();
            if(reverb == null)
                continue;
            await reverb.Trigger(choiceContext, true);
        }
    }

    public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext playerChoiceContext)
    {
        var enemies = CombatState.GetOpponentsOf(Owner.Creature)
            .Where(e => e.IsHittable).ToList();
        if (enemies.Count == 0) return enemies;

        await CreatureCmd.Damage(playerChoiceContext, enemies, new DamageVar(EvokeVal, ValueProp.Unpowered | ValueProp.Unblockable),
            Owner.Creature, _assignedCard, null);
        base.Evoke(playerChoiceContext);
        return enemies;
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ..base.ExtraHoverTips,
        HoverTipFactory.FromPower<Reverberation>()
    ];
}