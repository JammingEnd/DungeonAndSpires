using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Relics;
using DungeonsAndSpires.DungeonsAndSpiresCode.SpellSlots;
using InventoryLib.InventoryLibCode.Components;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Character.Mechanics.OtherworldyPatron.Items;

[InventoryItem(ItemRewardType.HALLWAY, 5)]
public class BagOfSouls : InventoryItem<BagOfSoulsRelic>{}

[Pool(typeof(WarlockRelicPool))]
public class BagOfSoulsRelic : DungeonsAndSpiresRelic
{
    public override RelicRarity Rarity => RelicRarity.Event;
    
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if(player != Owner)
            return;
        if (Owner.Creature.CombatState.RoundNumber == 1)
        {
            await SpellslotsCmd.IncreaseMaxSpellslots(choiceContext, Owner, 1, 2);
        }
    }
}