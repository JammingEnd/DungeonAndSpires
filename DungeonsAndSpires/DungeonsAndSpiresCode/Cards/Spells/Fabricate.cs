using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;

public class Fabricate() : SpellCard(4, 3, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override bool IsPlayable => Owner.PlayerCombatState.Hand.Cards.Count > 4;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 3, 3);
        var context = new BlockingPlayerChoiceContext();
        var selected = await CardSelectCmd.FromHand(context, Owner, prefs, model => true, this);
        int index = 0;
        foreach (var i in selected)
        {
            if(i != null)
            {

                CardModel transformTo = null;
                switch (index)
                {
                    case 0:
                        transformTo = ModelDb.CardPool<DASSimpleWeaponCardPool>().AllCards.Where(c => c.Type == CardType.Attack).ToList().UnstableShuffle(RunState.Rng.CombatCardGeneration).FirstOrDefault();
                        break;
                    case 1:
                        transformTo = ModelDb.CardPool<DASSimpleWeaponCardPool>().AllCards.Where(c => c.Type == CardType.Skill).ToList().UnstableShuffle(RunState.Rng.CombatCardGeneration).FirstOrDefault();
                        break;
                    case 2:
                        transformTo = ModelDb.CardPool<DASSimpleWeaponCardPool>().AllCards.Where(c => c.Type == CardType.Power).ToList().UnstableShuffle(RunState.Rng.CombatCardGeneration).FirstOrDefault();
                        break;
                }
                var card = Owner.Creature.CombatState.CreateCard(transformTo, Owner);
                card.EnergyCost.AddThisCombat(-1);
                CardCmd.Transform(i, card);
            }
            index++;
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}