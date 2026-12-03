using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;
using DungeonsAndSpires.DungeonsAndSpiresCode.Relics;
using InventoryLib.InventoryLibCode.Components;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Character.Mechanics.OtherworldyPatron.Items;

[InventoryItem(ItemRewardType.ELITE, 10)]
public class PowerGrasp : InventoryItem<PowerGraspRelic>{}

[Pool(typeof(WarlockRelicPool))]
public class PowerGraspRelic : DungeonsAndSpiresRelic, IOnPotencyGained
{
    public override RelicRarity Rarity => RelicRarity.Event;
    private bool _hasDrawn;
    
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if(player != Owner)
            return;
        _hasDrawn = false;
    }

    public async Task OnPotencyGained(PlayerChoiceContext choiceContext, Player player, int amount)
    {
        if (_hasDrawn)
            return;
        await CardPileCmd.Draw(choiceContext, 2, player);
        _hasDrawn = true;
    }
}