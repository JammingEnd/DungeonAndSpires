using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;

public class ElementalWeapon() : SpellCard(3, 1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var weapons = ModelDb.CardPool<DASSimpleWeaponCardPool>().AllCards.ToList()
            .UnstableShuffle(RunState.Rng.CombatCardGeneration).Take(6);
        List<CardModel> selection = weapons.ToList();
        var prefs = new CardSelectorPrefs(new LocString("cards", "DUNGEONSANDSPIRES-ELEMENTAL_WEAPON.selectionPrompt"), 1, 1);
        var context = new BlockingPlayerChoiceContext();
        var selected = await CardSelectCmd.FromSimpleGrid(context, selection, Owner, prefs);
        var card = selected.FirstOrDefault();
        if(card != null)
        {
            card = Owner.Creature.CombatState.CreateCard(card, Owner);
            if(IsUpgraded)
            {
                CardCmd.Upgrade(card);
            }
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
        }

        await PowerCmd.Apply<ElementalWeaponPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CoreKeywords.Prismatic)
    ];
}