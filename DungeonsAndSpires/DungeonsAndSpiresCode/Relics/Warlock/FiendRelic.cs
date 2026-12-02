using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using DungeonsAndSpires.DungeonsAndSpiresCode.SpellSlots;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Relics.Warlock;
[Pool(typeof(WarlockRelicPool))]
public class FiendRelic : SubclassRelic
{
    public override RelicRarity Rarity => RelicRarity.Event;
    public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<DemonWingsRelic>();
    // start each combat with 1 extra Empower Patron
    public override async Task InitialBonus() { }
    // increased fire damage + cold not removed when dealing fire damage
    public override async Task Act2Bonus() { }
    // Exhausting a card regains 1 spellslot
    public override async Task Act3Bonus() { }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer != Owner.Creature)
            return 1m;
        if (this.CurrentLevel >= 2)
        {
            if (cardSource.Keywords.Contains(CoreKeywords.Fire))
            {
                return 1.25m;
            }
        }
        return 1m;
    }

    public override async Task AfterPlayerTurnStartLate(PlayerChoiceContext choiceContext, Player player)
    {
        if(player != Owner)
            return;
        await PowerCmd.Apply<EmpowerPatronPower>(choiceContext, Owner.Creature, 1, Owner.Creature, null);
    }

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if(card.Owner != Owner)
            return;
        if(this.CurrentLevel < 3)
            return;
        await SpellslotsCmd.RestoreHighestMissingSlots(choiceContext, Owner, 1);
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<EmpowerPatronPower>(),
    ];
}