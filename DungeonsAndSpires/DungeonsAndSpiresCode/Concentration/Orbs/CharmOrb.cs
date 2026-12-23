using DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;

public class CharmOrb : SpellOrbModel, IOnPotencyChanged
{
    public override Color DarkenedColor { get; }
    
    public override async Task AfterOrbChanneled(PlayerChoiceContext choiceContext, Player player, OrbModel orb)
    {
        if (orb == this)
        {
            await ApplyStrength(choiceContext, Owner);
        }
    }

    public override async Task AfterOrbEvoked(PlayerChoiceContext choiceContext, OrbModel orb, IEnumerable<Creature> targets)
    {
        if (orb == this)
        {
            await ApplyStrength(choiceContext, Owner, true);
        }
    }

    public async Task OnPotencyChanged(PlayerChoiceContext choiceContext, Player player, int current, int currentAfterChange)
    {
        await ApplyStrength(choiceContext, player, true);
        await ApplyStrength(choiceContext, player);
    }

    private async Task ApplyStrength(PlayerChoiceContext ctx, Player player, bool invert = false)
    {
        var enemies = player.Creature.CombatState.HittableEnemies;
        decimal amount = invert ? PassiveVal : -PassiveVal;
        await PowerCmd.Apply<StrengthPower>(ctx, enemies, amount, player.Creature,
            _assignedCard);
    }
}