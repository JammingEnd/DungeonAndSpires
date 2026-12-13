using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Combo;

public abstract class TwoHandedPower : DungeonsAndSpiresPower
{
    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        if (cardSource is not MartialWeaponCard card || card.Owner?.Creature != Owner)
        {
            return 1m;
        }
        if (!card.Keywords.Contains(CoreKeywords.TwoHanded))
        {
            return 1m;
        }
        if (card.TwoHandedPower?.Id == Id)
        {
            return GetComboMultiplier(card.TwoHandedDamageMultiplier);
        }
        // if the card has switch, apply its multiplier too
        return Owner.GetPower<SwitchPower>() != null ? GetComboMultiplier(card.TwoHandedDamageMultiplier) : 1m;
    }

    // Amount is the combo counter. Each combo level scales the weapon's damage bonus.
    private decimal GetComboMultiplier(decimal baseMultiplier)
    {
        return 1m + (baseMultiplier - 1m) * Amount;
    }

    // for maverick
    public override async Task AfterRemoved(Creature oldOwner)
    {
        var maverick = oldOwner.GetPower<GreatswordMaverickPower>();
        if (maverick != null)
        {
            await maverick.OnTwoHandedLost();
        }
    }
}

public class HalberdTwoHandedPower : TwoHandedPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}
public class MaulTwoHandedPower : TwoHandedPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}
public class SpearTwoHandedPower : TwoHandedPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}
public class GreatswordTwoHandedPower : TwoHandedPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}
