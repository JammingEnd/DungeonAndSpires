using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Fighter;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Relics.Fighter;

[Pool(typeof(FighterRelicPool))]
public class EchoKnightRelic : SubclassRelic
{
    public override RelicRarity Rarity => RelicRarity.Event;
    public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<PulsatingHandguardRelic>();

    private bool _echoNextAttack;
    private bool _copyNextCard;
    
  
    // Act 1: gaining Second Wind replays your next attack.
    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (amount > 0m && power is SecondWindPower && power.Owner == Owner.Creature)
        {
            _echoNextAttack = true;
        }
        return Task.CompletedTask;
    }

    // flashes the relic when the next card is replayed
    public override Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner || cardPlay.Card.Type != CardType.Attack)
        {
            return Task.CompletedTask;
        }

        var pwer = Owner.Creature.GetPower<FighterSecondWindPower>();
        if (pwer != null && pwer.DisplayAmount == 1)
        {
            this.Status = RelicStatus.Active;
        }
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        this.Status = RelicStatus.Normal;
        return  Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner)
        {
            return;
        }
        
        bool echo = _echoNextAttack && cardPlay.Card.Type == CardType.Attack;
        if (!echo)
        {
            return;
        }

        _echoNextAttack = false;
        this.Status = RelicStatus.Normal;
        await CardCmd.AutoPlay(choiceContext, cardPlay.Card, cardPlay.Target);
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<FighterSecondWindPower>(),
    ];
}
