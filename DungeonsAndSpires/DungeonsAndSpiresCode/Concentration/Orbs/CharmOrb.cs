using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;

public class CharmOrb : SpellOrbModel
{
    public override Color DarkenedColor { get; }
    
    public override async Task AfterOrbChanneled(PlayerChoiceContext choiceContext, Player player, OrbModel orb)
    {
        if (orb == this)
        {
            var enemies = player.Creature.CombatState.HittableEnemies;
            await PowerCmd.Apply<StrengthPower>(choiceContext, enemies, -PassiveVal, player.Creature,
                _assignedCard);
        }
    }

    public override async Task AfterOrbEvoked(PlayerChoiceContext choiceContext, OrbModel orb, IEnumerable<Creature> targets)
    {
        if (orb == this)
        {
            var enemies = Owner.Creature.CombatState.HittableEnemies;
            await PowerCmd.Apply<StrengthPower>(choiceContext, enemies, PassiveVal, Owner.Creature,
                _assignedCard);
        }
    }
}