using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using DungeonsAndSpires.DungeonsAndSpiresCode.Tags;
using DungeonsAndSpires.DungeonsAndSpiresCode.Combo;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;

[Pool(typeof(DASMartialWeaponCardPool))]
public abstract class MartialWeaponCard(int cost, CardType type, CardRarity rarity, TargetType target) : CoreCard(cost, type, rarity, target)
{
    protected override HashSet<CardTag> CanonicalTags => [DASCoreCardtags.Weapon];

    // Whether this weapon is two-handed (drives the shared TwoHandedPower combo).
    public bool IsTwoHanded => Keywords.Contains(CoreKeywords.TwoHanded);

    // Damage multiplier while this weapon's two-handed stance is up.
    public virtual decimal TwoHandedDamageMultiplier => 1.1m;

    // handles the 'next weapon attack does potent damage'.
    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (cardSource != this || dealer != Owner.Creature || target == dealer)
        {
            return 0;
        }
        decimal bonus = base.ModifyDamageAdditive(target, amount, props, dealer, cardSource, cardPlay);
        if (Keywords.Contains(CoreKeywords.Potent))
        {
            bonus += Owner.PlayerCombatState?.GetPotency() ?? 0;
        }
        return bonus;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await base.AfterCardPlayed(choiceContext, cardPlay);

        if (cardPlay.Card == this && Keywords.Contains(CoreKeywords.Potent))
        {
            RemoveKeyword(CoreKeywords.Potent);
        }
    }
}
