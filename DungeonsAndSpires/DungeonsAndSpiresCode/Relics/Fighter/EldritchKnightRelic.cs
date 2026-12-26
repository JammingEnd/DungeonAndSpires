using MegaCrit.Sts2.Core.Extensions;
using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Ancients;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Fighter;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using DungeonsAndSpires.DungeonsAndSpiresCode.RestSite;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Relics.Fighter;

[Pool(typeof(FighterRelicPool))]
public class EldritchKnightRelic : SubclassRelic, IOnAncientDialogueDone, IOnRestSiteSpellOption
{
    public override RelicRarity Rarity => RelicRarity.Event;
    public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<ClearmetalBladeRelic>();
    
    [SavedProperty]
    public List<SerializableCard> PickedSpells { get; set; } = new();

    private bool _hasSelected;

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
        return base.BeforeCombatStart();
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
            var result = await CardPileCmd.Add(token, PileType.Deck);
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
        var allSpells = ModelDb.CardPool<DASSpellCardPool>().AllCards
            .Where(c => c.Rarity is CardRarity.Common or CardRarity.Uncommon)
            .ToList();
        allSpells.UnstableShuffle(Owner.RunState.Rng.CombatCardGeneration);

        bool noClearMetal = Owner.GetRelic<ClearmetalBladeRelic>() == null;
        int total = noClearMetal ? 9 : 18;
        
        var spells = allSpells.Take(total).ToList();
        if (spells.Count == 0)
        {
            return [];
        }

        var options = spells.Select(c => Owner.RunState.CreateCard(c, Owner)).ToList();
        CardSelectorPrefs prefs;
        if (noClearMetal)
        {
            prefs = new CardSelectorPrefs(new LocString("relics", "DUNGEONSANDSPIRES-ELDRITCH_KNIGHT_RELIC.selectionPrompt"), 3, Math.Min(3, options.Count));
        }
        else
        {
            prefs = new CardSelectorPrefs(new LocString("relics", "DUNGEONSANDSPIRES-ELDRITCH_KNIGHT_RELIC.selectionPrompt"), 0, Math.Min(6, options.Count));
        }
        var context = new BlockingPlayerChoiceContext();
        return await CardSelectCmd.FromSimpleGrid(context, options, Owner, prefs);
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<FighterSecondWindPower>(),
    ];
}
