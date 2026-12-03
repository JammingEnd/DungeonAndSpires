using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using DungeonsAndSpires.DungeonsAndSpiresCode.Relics;
using InventoryLib.InventoryLibCode.Components;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Character.Mechanics.OtherworldyPatron.Items;
[InventoryItem(ItemRewardType.HALLWAY, 15)]
public class VoidBlast : InventoryItem<VoidBlastRelic>{}

[Pool(typeof(WarlockRelicPool))]
public class VoidBlastRelic : DungeonsAndSpiresRelic
{
    public override RelicRarity Rarity => RelicRarity.Event;

    public override bool TryModifyKeywordsInCombat(CardModel card, ISet<CardKeyword> keywords)
    {
        if(card.Owner != Owner)
            return false;
        if(card is not EldritchBlast)
            return  false;
        keywords.Add(CoreKeywords.Cold);
        return true;
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CoreKeywords.Cold),
        HoverTipFactory.FromCard<EldritchBlast>()
    ];
}