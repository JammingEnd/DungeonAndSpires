using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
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
public class HighProfile : InventoryItem<HighProfileRelic>{}

[Pool(typeof(WarlockRelicPool))]
public class HighProfileRelic : DungeonsAndSpiresRelic
{
    public override RelicRarity Rarity => RelicRarity.Event;
    
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if(player != Owner)
            return;
        if (Owner.Creature.CombatState.RoundNumber < 4)
        {
            await PowerCmd.Apply<EmpowerPatronPower>(choiceContext, Owner.Creature, 1, Owner.Creature, null);
        }
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<EmpowerPatronPower>()
    ];
}