using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Relics.Rogue;

[Pool(typeof(RogueRelicPool))]
public class AssassinRelic : SubclassRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    
    public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<LeechingKnifeRelic>();

    private bool _firstAttackUsed;
    
    [SavedProperty]
    public int BankedVigor { get; set; }

    public override Task BeforeCombatStart()
    {
        _firstAttackUsed = false;
        return Task.CompletedTask;
    }

    // act1: the first attack deals double damage
    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (_firstAttackUsed || dealer != Owner.Creature || cardSource == null || target == dealer)
        {
            return 1m;
        }

        return cardSource.Owner == Owner && cardSource.Type == CardType.Attack ? 2m : 1m;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!_firstAttackUsed && cardPlay.Card.Owner == Owner && cardPlay.Card.Type == CardType.Attack)
        {
            _firstAttackUsed = true;
        }

        return Task.CompletedTask;
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<RogueHidePower>(),
    ];
}
