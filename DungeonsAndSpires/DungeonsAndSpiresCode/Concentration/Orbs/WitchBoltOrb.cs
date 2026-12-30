using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;

public class WitchBoltOrb : SpellOrbModel
{
    private Creature? _target;
    public override Color DarkenedColor { get; }

    public void SetTarget(Creature? target) => _target = target;

    public override async Task BeforeTurnEndOrbTrigger(PlayerChoiceContext choiceContext) => await Passive(choiceContext, _target);

    public override async Task Passive(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (target == null || target.IsDead)
        {
            target = Owner.RunState.Rng.CombatTargets.NextItem(CombatState.HittableEnemies);
        }
        
        await CreatureCmd.Damage(choiceContext, new[] { target }, PassiveVal, ValueProp.Unpowered, Owner.Creature,  _assignedCard, null);
    }

    public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext playerChoiceContext)
    {
        var enemies = CombatState.GetOpponentsOf(Owner.Creature)
            .Where(e => e.IsHittable).ToList();
        if (enemies.Count == 0) return enemies;
        base.Evoke(playerChoiceContext);
        return enemies;
    }
}