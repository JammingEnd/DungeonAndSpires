using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class GuardianOfFaithPower : DungeonsAndSpiresPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(0)];


    public override CardLocation ModifyCardPlayResultLocation(
        CardModel card,
        bool isAutoPlay,
        ResourceInfo resources,
        CardLocation location)
    {
        if (card.Owner.Creature != Owner || !IsCantripOrNonSpell(card) || card.IsDupe || DynamicVars.Cards.IntValue >= Amount || card.Keywords.Contains(CardKeyword.Exhaust))
            return location;
        location.pileType = PileType.Draw;
        location.position = CardPilePosition.Top;
        location.player = Owner.Player;
        return location;
    }
    public override Task AfterModifyingCardPlayResultLocation(CardModel card, CardLocation location)
    {
        Flash();
        DynamicVars.Cards.BaseValue++;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }
    
    public override Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains<Creature>(Owner)) return Task.CompletedTask;
        DynamicVars.Cards.BaseValue = 0;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }
    

    private static bool IsCantripOrNonSpell(CardModel card) => card is not SpellCard spell || spell.Level == 0;
    
}