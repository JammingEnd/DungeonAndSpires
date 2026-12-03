using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Relics.Warlock;

[Pool(typeof(WarlockRelicPool))]
public class HexbladeRelic : SubclassRelic
{
    public override RelicRarity Rarity => RelicRarity.Event;
    public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<PatronBladeRelic>();
    // on turn start, a random simpleWeapon card turns into a Martial weapon card of the same cost and type
    public override async Task InitialBonus() { }
    // Weapon damage scales with Potency
    public override async Task Act2Bonus() { }
    // A random enemy gains a mark on Combat start, doubling the damage potency adds to weapon attacks on that target
    public override async Task Act3Bonus() { }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (this.CurrentLevel >= 3)
        {
            if (player.Creature.CombatState.RoundNumber == 1)
            {
                var target = Owner.RunState.Rng.CombatTargets.NextItem(Owner.Creature.CombatState.HittableEnemies);
                await PowerCmd.Apply<HexMarkPower>(choiceContext, target, 1, Owner.Creature, null);
            }
        }
        
        if(player != Owner)
            return;
        var hand = PileType.Hand.GetPile(Owner).Cards.Where(c => c is SimpleWeaponCard);
        if (hand.Count() <= 0)
            return;
        var card = Owner.RunState.Rng.CombatCardSelection.NextItem(hand);

        var newCard = ModelDb.CardPool<DASMartialWeaponCardPool>().AllCards.Where(c =>
            c.EnergyCost.Canonical == card.EnergyCost.Canonical && c.Type == card.Type);
        if(!newCard.Any())
            return;
        var chosen = Owner.RunState.Rng.CombatCardGeneration.NextItem(newCard);
        var created = Owner.Creature.CombatState.CreateCard(chosen, Owner);
        await CardCmd.Transform(card, created);
    }

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (dealer != Owner.Creature || this.CurrentLevel < 2 || cardSource is SpellCard)
            return 0;

        int multiplier = 1;
        if (target != null)
        {
            multiplier = target.GetPower<HexMarkPower>() == null ? 1 : 2;
        }
        return (Owner.PlayerCombatState?.GetPotency() ?? 0) * multiplier;
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<EmpowerPatronPower>(),
        new HoverTip(
            new LocString("static_hover_tips", "DUNGEONSANDSPIRES-WEAPON_TYPES.title"),
            new LocString("static_hover_tips", "DUNGEONSANDSPIRES-WEAPON_TYPES.description")),
    ];
}