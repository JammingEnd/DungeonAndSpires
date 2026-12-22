using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class GuardianOfFaithPower : DungeonsAndSpiresPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    
    
    public override int DisplayAmount
    {
        get => Math.Max(0, Amount - GetInternalData<Data>().CantripsPlayed);
    }

    protected override object InitInternalData() => new Data();
    
    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        SetCantripsPlayed(CombatManager.Instance.History.Entries.OfType<CardPlayStartedEntry>().Count<CardPlayStartedEntry>(e => e.CardPlay.Card.Type == CardType.Attack && e.CardPlay.Player == Owner.Player && e.CardPlay.Resources.EnergyValue == 0 && e.HappenedThisTurn(CombatState)));
        return Task.CompletedTask;
    }

    public override CardLocation ModifyCardPlayResultLocation(
        CardModel card,
        bool isAutoPlay,
        ResourceInfo resources,
        CardLocation location)
    {
        if (card.Owner.Creature != Owner || (card is SpellCard spell && spell.Level != 0) || card.IsDupe || GetInternalData<Data>().CantripsPlayed >= Amount)
            return location;
        location.pileType = PileType.Draw;
        location.position = CardPilePosition.Top;
        location.player = Owner.Player;
        return location;
    }
    
    public override Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains<Creature>(Owner)) return Task.CompletedTask;
        SetCantripsPlayed(0);
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }
    
    public override Task AfterModifyingCardPlayResultLocation(CardModel card, CardLocation location)
    {
        Flash();
        SetCantripsPlayed(GetInternalData<Data>().CantripsPlayed + 1);
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }
    
    public void SetCantripsPlayed(int value)
    {
        GetInternalData<Data>().CantripsPlayed = value;
        InvokeDisplayAmountChanged();
    }

    public class Data
    {
        public int CantripsPlayed;
    }
}