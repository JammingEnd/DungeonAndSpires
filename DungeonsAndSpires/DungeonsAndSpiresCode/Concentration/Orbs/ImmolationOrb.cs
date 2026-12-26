using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;

public class ImmolationOrb : SpellOrbModel
{
    public override Color DarkenedColor { get; }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        if (cardSource != null && (cardSource.Keywords.Contains(CoreKeywords.Fire) ||
                                   cardSource.Keywords.Contains(CoreKeywords.Prismatic)))
        {
            return 1.5m;
        }

        return 1;
    }

    public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext playerChoiceContext)
    {
        var enemies = CombatState.GetOpponentsOf(Owner.Creature).Where(e => e.IsHittable).ToList();
        if (enemies.Count == 0) return enemies;
        PlayEvokeSfx(); // call before dealing damage so sound plays with the hit
        int amount = this.Duration * 10; // Duration * 10 damage
        await CreatureCmd.Damage(playerChoiceContext, CombatState.Creatures, new DamageVar(amount, ValueProp.Unpowered), Owner.Creature);
        base.Evoke(playerChoiceContext);
        return enemies;
    }
}