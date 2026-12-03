using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;
using DungeonsAndSpires.DungeonsAndSpiresCode.Relics;
using InventoryLib.InventoryLibCode.Components;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Enchantments;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Character.Mechanics.OtherworldyPatron.Items;

[InventoryItem(ItemRewardType.CHEST, 10)]
public class LifeLeech : InventoryItem<LifeLeechRelic>
{
    
}

[Pool(typeof(WarlockRelicPool))]
public class LifeLeechRelic : DungeonsAndSpiresRelic
{
    public override RelicRarity Rarity => RelicRarity.Event;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        await Enchant(choiceContext, player);
    }

    public override async Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if(creator != Owner)
            return;
        if(card is not EldritchBlast || card.Enchantment != null)
            return;
        CardCmd.Enchant<Sown>(card, 1);
    }

    private async Task Enchant(PlayerChoiceContext choiceContext, Player player)
    {
        if(player != Owner)
            return;
        var cards = Owner.PlayerCombatState.AllCards.Where(c => c is EldritchBlast && c.Enchantment == null).ToArray();
        foreach (var card in cards)
        {
            CardCmd.Enchant<Sown>(card, 1);
        }
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ..HoverTipFactory.FromEnchantment<Sown>(),
        HoverTipFactory.FromCard<EldritchBlast>()
    ];
}