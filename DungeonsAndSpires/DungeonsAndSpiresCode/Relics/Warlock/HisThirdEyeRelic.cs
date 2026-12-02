using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Relics.Warlock;

// Generate a random Cantrip in your hand each turn. ALL cantrips are upgraded
[Pool(typeof(WarlockRelicPool))]
public class HisThirdEyeRelic : DungeonsAndSpiresRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner)
            return;
        var cantrips = ModelDb.CardPool<DASSpellCardPool>().AllCards
            .Where(c => c is SpellCard spellcard && spellcard.Level == 0);
        if (cantrips.Any())
        {
            var selected = Owner.RunState.Rng.CombatCardGeneration.NextItem(cantrips);
            var created = Owner.Creature.CombatState.CreateCard(selected, Owner);
            CardCmd.Upgrade(created);
            await CardPileCmd.AddGeneratedCardToCombat(created, PileType.Hand, Owner);
        }
        var allCantrips = Owner.PlayerCombatState.AllCards.Where(c => c is SpellCard spellcard && spellcard.Level == 0 && c.IsUpgraded == false);
        foreach (var card in allCantrips)
        {
            CardCmd.Upgrade(card);
        }
    }
    
    
    
}