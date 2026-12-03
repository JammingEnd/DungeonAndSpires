using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using DungeonsAndSpires.DungeonsAndSpiresCode.Relics;
using InventoryLib.InventoryLibCode.Components;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Character.Mechanics.OtherworldyPatron.Items;

[InventoryItem(ItemRewardType.HALLWAY, 7)]
public class PaculiarRitual : InventoryItem<PaculiarRitualRelic>{}

[Pool(typeof(WarlockRelicPool))]
public class PaculiarRitualRelic : DungeonsAndSpiresRelic
{
    public override RelicRarity Rarity => RelicRarity.Event;
    
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if(player != Owner)
            return;
        if (Owner.Creature.CombatState.RoundNumber == 1)
        {
            var cards = Owner.PlayerCombatState.AllCards.Where(c =>
                c is SpellCard spellCard && spellCard.Level > 0 && !spellCard.Keywords.Contains(CoreKeywords.Ritual)).ToList();

            var selected = cards.UnstableShuffle(Owner.RunState.Rng.CombatCardSelection).Take(2);
            foreach (var card in selected)
            {
                CardCmd.ApplyKeyword(card, CoreKeywords.Ritual);
                CardCmd.Preview(card);
            }
        }
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CoreKeywords.Ritual)
    ];
}