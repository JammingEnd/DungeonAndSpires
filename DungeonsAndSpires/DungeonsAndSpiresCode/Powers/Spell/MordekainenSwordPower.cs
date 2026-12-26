using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class MordekainenSwordPower : DungeonsAndSpiresPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private CardPlayedState _currentState;
    
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if(cardPlay.Player != Owner.Player) return;

        if (cardPlay.Card is SpellCard spell && spell.Level == 0)
        {
            _currentState = CardPlayedState.CANTRIP;
        }
        else if(cardPlay.Card is not SpellCard)
        {
            _currentState = CardPlayedState.NON_SPELL;
        }
    }

    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        if (card.Owner == Owner.Player && card is SpellCard spell && spell.Level == 0 && _currentState == CardPlayedState.NON_SPELL)
        {
            _currentState = CardPlayedState.NONE;
            return playCount + 1;
        }

        return playCount;
    }

    public override CardLocation ModifyCardPlayResultLocation(CardModel card, bool isAutoPlay, ResourceInfo resources,
        CardLocation cardLocation)
    {
        if (card.Owner == Owner.Player  && card is not SpellCard && _currentState == CardPlayedState.CANTRIP)
        {
            _currentState = CardPlayedState.NONE;
            cardLocation.pileType = PileType.Draw;
            cardLocation.position = CardPilePosition.Top;
        }
        return cardLocation;
    }

    private enum CardPlayedState
    {
        NONE,
        CANTRIP,
        NON_SPELL
    }
}