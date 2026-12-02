using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using DungeonsAndSpires.DungeonsAndSpiresCode.SpellSlots;
using DungeonsAndSpires.DungeonsAndSpiresCode.Tags;
using InventoryLib.InventoryLibCode.Components;
using InventoryLib.InventoryLibCode.Patches;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Relics.Warlock;

[Pool(typeof(WarlockRelicPool))]
public class GreatOneRelic : SubclassRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<HisThirdEyeRelic>();
    public override async Task InitialBonus() { }

    // gain extra Slots
    public override async Task Act2Bonus()
    {
        InventoryManagerHandler.Instance.GetManager(Owner).DecreaseHiddenSlots(2);
    }

    public override async Task Act3Bonus()
    {
        _cantripsCasted = 0;
        InvokeDisplayAmountChanged();
    }

    private int _cantripsCasted;
    public override int DisplayAmount => _cantripsCasted;

    // act1, playing cantrips that cost energy draws a card
    // act3, after playing 3 cantrips, gain a spellslot
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner)
            return;
        if (cardPlay.Card.Tags.Contains(DASCoreCardtags.Cantrip))
        {
            if (this.CurrentLevel >= 3)
            {
                if(_cantripsCasted == 3)
                    _cantripsCasted = 0;
                
                _cantripsCasted++;
                InvokeDisplayAmountChanged();
                await SpellslotsCmd.AddSpellSlotForLevel(choiceContext, cardPlay.Player, 1);
            }
            if(cardPlay.Card.EnergyCost.GetResolved() > 0) 
                await CardPileCmd.Draw(choiceContext, cardPlay.Card.Owner);
        }
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<EmpowerPatronPower>(),
    ];
}