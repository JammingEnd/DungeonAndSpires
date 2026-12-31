using BaseLib.Abstracts;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Metamagic;

public class MetamagicSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        int magik = player.PlayerCombatState.GetMetamagic();

        // Always advance the shared CombatCardGeneration RNG exactly once per turn, regardless of
        // which branch below runs. The branch is gated on metamagic (a non-checksummed SpireField),
        // so a conditional draw could make the two machines advance their RNG counters differently
        // if that value ever drifts, cascading into a state divergence.
        bool quickened = player.RunState.Rng.CombatCardGeneration.NextInt(2) == 0;

        if (magik is >= 2 and < 4)
        {
            CardModel newCard = quickened
                ? player.Creature.CombatState.CreateCard<QuickendSpell>(player)
                : player.Creature.CombatState.CreateCard<HeightenedSpell>(player);
            await CardPileCmd.AddGeneratedCardToCombat(newCard, PileType.Hand, player, CardPilePosition.Top);
        }
        else if (magik >= 4)
        {
            var quickend = player.Creature.CombatState.CreateCard<QuickendSpell>(player);
            var heightened = player.Creature.CombatState.CreateCard<HeightenedSpell>(player);
            await CardPileCmd.AddGeneratedCardToCombat(heightened, PileType.Hand, player, CardPilePosition.Top);
            await CardPileCmd.AddGeneratedCardToCombat(quickend, PileType.Hand, player, CardPilePosition.Top);
        }
       await MetamagicCmd.Set(choiceContext, player, 4);
    }
}