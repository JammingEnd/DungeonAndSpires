using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;

public class HasteOrb : SpellOrbModel
{
    public override Color DarkenedColor { get; }

    public override decimal ModifyMaxEnergy(Player player, decimal amount)
    {
        if (player == Owner)
        { 
            return amount + 1;
        }

        return amount;
    }

    public override async Task AfterOrbChanneled(PlayerChoiceContext choiceContext, Player player, OrbModel orb)
    {
        if (orb == this)
        {
            await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, PassiveVal, player.Creature,
                _assignedCard);
        }
    }
    public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext choiceContext)
    {
        var enemies = CombatState.GetOpponentsOf(Owner.Creature)
            .Where(e => e.IsHittable).ToList();
        if (enemies.Count == 0) return enemies;

        await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, -PassiveVal, Owner.Creature, _assignedCard);
        base.Evoke(choiceContext);
        return enemies;
    }
}