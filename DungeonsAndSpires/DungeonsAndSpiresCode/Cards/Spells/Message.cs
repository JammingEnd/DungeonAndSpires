using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using DungeonsAndSpires.DungeonsAndSpiresCode.SpellSlots;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;


public class Message() : SpellCard(0, 1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var hand = Owner.PlayerCombatState.Hand.Cards;
        var prefs = new CardSelectorPrefs(new LocString("cards", "DUNGEONSANDSPIRES-MESSAGE.selectionPrompt"), 1);
        var selected = await CardSelectCmd.FromHand(choiceContext, Owner, prefs, model => !model.Keywords.Contains(CoreKeywords.Ritual) && model is SpellCard spell && spell.Level > 0, this);
        if (selected != null)
        {
            var card = selected.FirstOrDefault();
            card.AddKeyword(CoreKeywords.Ritual);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CoreKeywords.Ritual)
    ];
}