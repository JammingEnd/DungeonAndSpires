using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;

public class ProjectImageOrb : SpellOrbModel
{
    public override Color DarkenedColor { get; }

    private CardModel[] _selectedCards;
    
    public void SetSelectedCards(CardModel[] selectedCards)
    {
        _selectedCards = selectedCards;
        foreach (var card in _selectedCards)
        {
            
        }
    }
    
    public override async Task BeforeTurnEndOrbTrigger(PlayerChoiceContext choiceContext) => await Passive(choiceContext, null);

    public override async Task Passive(PlayerChoiceContext choiceContext, Creature? target)
    {
        foreach (var card in _selectedCards)
        {
            var enemies = CombatState.GetOpponentsOf(Owner.Creature).Where(e => e.IsHittable).ToList();
            if (enemies.Count == 0) return;
            Creature passiveTarget = null;
            if (card.Type == CardType.Attack)
            {
                passiveTarget = target ?? Owner.RunState.Rng.CombatTargets.NextItem(enemies)!;
            }
            else
            {
                passiveTarget = Owner.Creature;
            }
            await CardCmd.AutoPlay(choiceContext, card, passiveTarget);
        }
    }

    public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext playerChoiceContext)
    {
        var enemies = CombatState.GetOpponentsOf(Owner.Creature).Where(e => e.IsHittable).ToList();
        if (enemies.Count == 0) return enemies;
        PlayEvokeSfx(); // call before dealing damage so sound plays with the hit
        foreach (var card in _selectedCards)
        {
           await CardCmd.Exhaust(playerChoiceContext, card);
        }
        base.Evoke(playerChoiceContext);
        return enemies;
    }
}