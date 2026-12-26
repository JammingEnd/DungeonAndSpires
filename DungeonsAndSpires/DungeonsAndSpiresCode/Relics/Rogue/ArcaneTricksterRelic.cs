using MegaCrit.Sts2.Core.Extensions;
using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;
using DungeonsAndSpires.DungeonsAndSpiresCode.Ancients;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using DungeonsAndSpires.DungeonsAndSpiresCode.RestSite;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Relics.Rogue;

[Pool(typeof(RogueRelicPool))]
public class ArcaneTricksterRelic : SubclassRelic, IOnAncientDialogueDone, IOnRestSiteSpellOption
{
    public override RelicRarity Rarity => RelicRarity.Event;
    public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<GhostGlovesRelic>();
    
    [SavedProperty]
    public List<SerializableCard> PickedSpells { get; set; } = new();

    private bool _hasSelected;
    // act1: choose spells
    public async Task OnAncientDialogueDone(AncientEventModel ancient)
    {
        if (_hasSelected)
        {
            return;
        }
        _hasSelected = true;
        await OptionSelection();
    }
    public override bool TryModifyRestSiteOptions(Player player, ICollection<RestSiteOption> options)
    {
        if (player != Owner)
        {
            return false;
        }

        options.Add(new SpellSelectionRestSiteOption(player));
        return true;
    }

    public override Task BeforeCombatStart()
    {
        _hasSelected = false;
        return Task.CompletedTask;
    }
    private async Task OptionSelection()
    {
        var picked = await GetPickedSpells();
        
        foreach (var stored in PickedSpells)
        {
            if (stored.Id is not { } id)
            {
                continue;
            }
            var card = Owner.Deck.Cards.FirstOrDefault(c => c.Id == id && c.CurrentUpgradeLevel == stored.CurrentUpgradeLevel);
            if (card != null)
            {
                await CardPileCmd.RemoveFromDeck(card);
            }
        }
        PickedSpells.Clear();

        foreach (var token in picked)
        {
            var card = Owner.RunState.CreateCard(token, Owner);
            card.AddKeyword(CardKeyword.Retain);
            var result = await CardPileCmd.Add(card, PileType.Deck);
            CardCmd.PreviewCardPileAdd(result); 
            
            PickedSpells.Add(result.cardAdded.ToSerializable());
        }
    }
    public async Task OnRestSiteSpellSelected(Player player)
    {
        await OptionSelection();
    }

    private async Task<IEnumerable<CardModel>> GetPickedSpells()
    {
        var options = ModelDb.CardPool<DASSpellCardPool>().AllCards
            .Where(c => c.Rarity is CardRarity.Common or CardRarity.Uncommon && c is SpellCard spell && (spell.Level <= 3 && spell.MultiplayerConstraint != CardMultiplayerConstraint.MultiplayerOnly))
            .ToList();
        options.UnstableShuffle(Owner.RunState.Rng.CombatCardGeneration);
        var spells = options.Take(5).ToList();
        var prefs = new CardSelectorPrefs(new LocString("relics", "DUNGEONSANDSPIRES-ARCANE_TRICKSTER_RELIC.selectionPrompt"), 2, 2);
        var context = new BlockingPlayerChoiceContext();
        return await CardSelectCmd.FromSimpleGrid(context, spells, Owner, prefs);
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<RogueHidePower>(),
    ];
}
