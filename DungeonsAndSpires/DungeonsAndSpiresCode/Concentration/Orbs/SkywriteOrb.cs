using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;

public class SkywriteOrb : SpellOrbModel
{
    public override Color DarkenedColor { get; }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        var cards = ModelDb.CardPool<DASSpellCardPool>().AllCards;
        var card = Owner.RunState.Rng.CombatCardSelection.NextItem(cards);
        var inst = CombatState.CreateCard(card, Owner);
        inst.AddKeyword(CoreKeywords.Scrolled);
        await CardPileCmd.AddGeneratedCardToCombat(inst, PileType.Hand, Owner);
    }

    public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext playerChoiceContext)
    {
        var enemies = CombatState.GetOpponentsOf(Owner.Creature).Where(e => e.IsHittable).ToList();
        if (enemies.Count == 0) return enemies;

        var cards = Owner.PlayerCombatState.DrawPile.Cards.Where(c => !c.Keywords.Contains(CardKeyword.Ethereal));
        if (cards.Any())
        {
            var card = Owner.RunState.Rng.CombatCardSelection.NextItem(cards);
            card.AddKeyword(CardKeyword.Ethereal);
            CardCmd.Preview(card);
        }
        
        base.Evoke(playerChoiceContext);
        return enemies;
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CoreKeywords.Scrolled)
    ];
}