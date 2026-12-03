using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Statusses;
using DungeonsAndSpires.DungeonsAndSpiresCode.Relics;
using InventoryLib.InventoryLibCode.Components;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Character.Mechanics.OtherworldyPatron.Items;

[InventoryItem(ItemRewardType.ELITE, 5)]
public class EchoingEvil : InventoryItem<EchoingEvilRelic>{}

[Pool(typeof(WarlockRelicPool))]
public class EchoingEvilRelic : DungeonsAndSpiresRelic
{
    public override RelicRarity Rarity => RelicRarity.Event;

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if(card.Owner != Owner)
            return;
        if(card is not ArcaneExhaustion arcaneExhaustion)
            return;
        int amount = (int)(arcaneExhaustion.Level * 0.5);
        await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, Owner.Creature, amount, Owner.Creature, null);
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<ArcaneExhaustion>()
    ];
}