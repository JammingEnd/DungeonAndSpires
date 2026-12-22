using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;

public class Shillelagh() : SpellCard(0, 1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var cards = ModelDb.CardPool<DASSimpleWeaponCardPool>().AllCards.Where(c => c.Rarity == CardRarity.Common);
        var selected = Owner.RunState.Rng.CombatCardGeneration.NextItem(cards);
        var card = CombatState.CreateCard(selected, Owner);
        card.BaseReplayCount += 1;
        card.AddKeyword(CardKeyword.Exhaust);
        card.EnergyCost.AddThisCombat(0);
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}