using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;

public class ProjectImage() : SpellCard(7, 3, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CardVars =>
    [
        new CardsVar(2),
        new IntVar("orbTurns", 2)
    ];

    protected override bool IsPlayable => Owner.PlayerCombatState.Hand.Cards.Count > 3;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // index = 2 -> playcount = 3
        if(cardPlay.PlayCount - 1 != cardPlay.PlayIndex) return;
        
        int cardsNum = DynamicVars.Cards.IntValue;
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, cardsNum, cardsNum);
        var context = new BlockingPlayerChoiceContext();
        var selected = await CardSelectCmd.FromHand(context, Owner, prefs, model => model.Type != CardType.Power, this);
        foreach (var card in selected)
        {
            //card.AddKeyword(CardKeyword.Unplayable);
            card.EnergyCost.SetThisCombat(-1);
            card.AddKeyword(CoreKeywords.Scrolled);
            card.RemoveKeyword(CardKeyword.Exhaust);
            /*var nCard = NCard.FindOnTable(card);
            await CardPileCmd.RemoveFromCombat(card, true);
            card.HasBeenRemovedFromState = false;
            nCard?.QueueFreeSafely();*/
        }
        var orb = (ProjectImageOrb)ModelDb.Orb<ProjectImageOrb>().ToMutable();
        orb.SetValue(this, DynamicVars["orbTurns"].IntValue, 0, 0, false);
        orb.SetSelectedCards(selected.ToArray());
        await OrbCmd.Channel(choiceContext, orb, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromOrb<ProjectImageOrb>(),
        HoverTipFactory.FromKeyword(CoreKeywords.Concentration)
    ];
}