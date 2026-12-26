using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;

public class DelayedFireballOrb : SpellOrbModel
{
    public override Color DarkenedColor { get; }

    public override decimal EvokeVal => _assignedCard.DynamicVars.Damage.IntValue * 0.5m;
    public override async Task BeforeTurnEndOrbTrigger(PlayerChoiceContext choiceContext) => await Passive(choiceContext, null);
    public override async Task Passive(PlayerChoiceContext choiceContext, Creature? target)
    {
       _assignedCard.DynamicVars.Damage.UpgradeValueBy(PassiveVal);
    }
    
    public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext playerChoiceContext)
    {
        var enemies = CombatState.GetOpponentsOf(Owner.Creature)
            .Where(e => e.IsHittable).ToList();
        if (enemies.Count == 0) return enemies;
        var target = Owner.RunState.Rng.CombatTargets.NextItem(enemies);
        await CreatureCmd.Damage(playerChoiceContext, target, new DamageVar(EvokeVal, ValueProp.Unpowered),
            Owner.Creature, _assignedCard, null);
        
        base.Evoke(playerChoiceContext);
        return enemies;
    }
}