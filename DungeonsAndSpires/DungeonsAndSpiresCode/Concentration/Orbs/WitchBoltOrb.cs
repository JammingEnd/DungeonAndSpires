using BaseLib.Abstracts;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;

public class WitchBoltOrb : SpellOrbModel
{
    public override Color DarkenedColor { get; }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if(player != Owner) return;
        var _target = Owner.RunState.Rng.CombatTargets.NextItem(CombatState.HittableEnemies);
        await PowerCmd.Apply<ShockedPower>(choiceContext, _target, PassiveVal, Owner.Creature, _assignedCard);
    }

    public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext playerChoiceContext)
    {
        var enemies = CombatState.GetOpponentsOf(Owner.Creature)
            .Where(e => e.IsHittable).ToList();
        if (enemies.Count == 0) return enemies;
        var target = Owner.RunState.Rng.CombatTargets.NextItem(enemies);
        await CreatureCmd.Damage(playerChoiceContext, new[] { target }, EvokeVal, ValueProp.Unpowered, Owner.Creature,  _assignedCard, null);
        base.Evoke(playerChoiceContext);
        return enemies;
    }
}