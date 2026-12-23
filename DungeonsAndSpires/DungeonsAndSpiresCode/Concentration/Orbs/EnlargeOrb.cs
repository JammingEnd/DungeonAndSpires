using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;

public class EnlargeOrb : SpellOrbModel
{
    public override Color DarkenedColor { get; }
    
    public override async Task AfterOrbChanneled(PlayerChoiceContext choiceContext, Player player, OrbModel orb)
    {
        if (orb == this)
        {
            await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, PassiveVal, player.Creature,
                _assignedCard);
        }
    }
    
    public override async Task AfterOrbEvoked(PlayerChoiceContext choiceContext, OrbModel orb, IEnumerable<Creature> targets)
    {
        if (orb == this)
        {
            await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, -PassiveVal, Owner.Creature,
                _assignedCard);
        }
    }
    public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext choiceContext)
    {
        var enemies = CombatState.GetOpponentsOf(Owner.Creature)
            .Where(e => e.IsHittable).ToList();
        if (enemies.Count == 0) return enemies;

        var enemy = Owner.RunState.Rng.CombatTargets.NextItem(enemies);
        
        await PowerCmd.Apply<WeakPower>(choiceContext, enemy, 1, Owner.Creature, _assignedCard);
        
        return enemies;
    }
}