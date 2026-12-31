using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using DungeonsAndSpires.DungeonsAndSpiresCode.SpellSlots;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;

public class Catapult() : SpellCard(1, 1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CoreKeywords.Ritual];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(1),
        new IntVar("Slots", 2)
    ];

    protected override bool IsPlayable => Owner.PlayerCombatState.Hand.Cards.Any(c => c.Type == CardType.Status);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1, DynamicVars.Cards.IntValue);
        Func<CardModel, bool> filter = c => c.Type == CardType.Status;
        var selected = await CardSelectCmd.FromHand(choiceContext, Owner, prefs, filter, this);
        foreach (var card in selected)
        {
            await CardCmd.Exhaust(choiceContext, card);
        }

        await SpellslotsCmd.RestoreLowestMissingSlots(choiceContext, Owner, DynamicVars.Cards.IntValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
        DynamicVars["Slots"].UpgradeValueBy(2);
    }
}