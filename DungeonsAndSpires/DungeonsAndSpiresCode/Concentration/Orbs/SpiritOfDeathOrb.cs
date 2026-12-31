using BaseLib.Extensions;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using Godot;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;

public class SpiritOfDeathOrb : SpellOrbModel
{
    public override Color DarkenedColor { get; }

    public override async Task BeforeTurnEndOrbTrigger(PlayerChoiceContext choiceContext) =>
        await Passive(choiceContext, null);

    public override async Task Passive(PlayerChoiceContext choiceContext, Creature? target)
    {
        var enemy = Owner.RunState.Rng.CombatTargets.NextItem(CombatState.HittableEnemies);
        if(enemy == null || enemy.IsDead) return;
        await CreatureCmd.Damage(choiceContext, enemy, Owner.PlayerCombatState.ExhaustPile.Cards.Count,
            ValueProp.Unpowered, Owner.Creature, _assignedCard, null);
    }
    
    public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext choiceContext)
    {
        var enemies = CombatState.GetOpponentsOf(Owner.Creature)
            .Where(e => e.IsHittable).ToList();
        if (enemies.Count == 0) return enemies;

        var cards = Owner.PlayerCombatState.DrawPile.Cards;
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 0, 1);
        var selected = await CardSelectCmd.FromSimpleGrid(choiceContext, cards, Owner, prefs);
        var card = selected.FirstOrDefault();
        if (card != null)
        {
           await CardCmd.Exhaust(choiceContext, card);
        }
        base.Evoke(choiceContext);
        return enemies;
    }
}