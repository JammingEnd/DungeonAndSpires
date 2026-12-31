using BaseLib.Abstracts;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Singletons;

public class QuickenedHandler() : CustomSingletonModel(HookType.Combat)
{
    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        if (card.Keywords.Contains(CoreKeywords.Quickened))
        {
            if (!card.DynamicVars.ContainsKey("HitCount") && !card.DynamicVars.ContainsKey("Hits"))
            {
                return playCount + 1;
            }
        }
        return playCount;
    }

    public override int ModifyAttackHitCount(AttackCommand attack, int hitCount)
    {
        //TODO: plays 5 times.fix later
        return (hitCount <= 1) || !(attack.ModelSource is CardModel modelSource) || modelSource.Type != CardType.Attack || !modelSource.Keywords.Contains(CoreKeywords.Quickened) ? hitCount : hitCount + 1;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card is QuickendSpell)
        {
            var hand = cardPlay.Player.PlayerCombatState.Hand.Cards;
            var card = hand.FirstOrDefault(c => c.DynamicVars.ContainsKey("HitsBase"));
            if (card != null)
            {
                card.DynamicVars["HitsBase"].BaseValue++;
            }
        }
    }
}