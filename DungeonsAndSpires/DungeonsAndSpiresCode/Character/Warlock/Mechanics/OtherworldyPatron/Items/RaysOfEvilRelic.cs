using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;
using DungeonsAndSpires.DungeonsAndSpiresCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Character.Mechanics.OtherworldyPatron.Items;


[Pool(typeof(WarlockRelicPool))]
// gain 2 eldritch blast cards
public class RaysOfEvilRelic : DungeonsAndSpiresRelic
{
    public override RelicRarity Rarity => RelicRarity.Event;

    public override async Task AfterObtained()
    {
        for (int i = 0; i < 2; i++)
        {
            var card = ModelDb.Card<EldritchBlast>();
            var created = Owner.RunState.CreateCard(card, Owner);
            await CardPileCmd.Add(created, PileType.Deck);
            CardCmd.Preview(card);
        }
    }

    public override async Task AfterRemoved()
    {
        var cards = Owner.Deck.Cards.Where(c => c is EldritchBlast).Take(2).ToArray();
        foreach (var card in cards)
        {
            await CardPileCmd.RemoveFromDeck(card);
        }
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<EldritchBlast>()
    ];
}