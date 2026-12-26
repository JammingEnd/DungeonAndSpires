using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Fighter;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Relics.Fighter;

[Pool(typeof(FighterRelicPool))]
public class BattleMasterRelic : SubclassRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<MastersManualRelic>();
    
    private CardModel? _retainedByRelic;

    public override async Task BeforeCombatStart()
    {
        await GenerateManeuver(new BlockingPlayerChoiceContext());
    }

    private async Task GenerateManeuver(PlayerChoiceContext choiceContext, bool random = false)
    {
        var options = new List<CardModel>
        {
            Owner.RunState.CreateCard(ModelDb.Card<BaitAndSwitch>(), Owner),
            Owner.RunState.CreateCard(ModelDb.Card<QuickToss>(), Owner),
            Owner.RunState.CreateCard(ModelDb.Card<MenacingAttack>(), Owner)
        };
        CardModel chosen;
        if (random)
        {
            chosen = Owner.RunState.Rng.CombatCardGeneration.NextItem(options);
        }
        else
        {
            var prefs = new CardSelectorPrefs(new LocString("relics", "DUNGEONSANDSPIRES-BATTLE_MASTER_RELIC.selectionPrompt"), 1, 1);
            var picked = await CardSelectCmd.FromSimpleGrid(choiceContext, options, Owner, prefs);
            chosen = picked.FirstOrDefault();
            if (chosen == null)
            {
                return;
            }
        }
        
        
        await AddManeuver(ModelDb.GetById<CardModel>(chosen.Id));
    }

    private async Task AddManeuver(CardModel canonical)
    {
        var combatState = Owner.Creature.CombatState;
        if (combatState == null)
        {
            return;
        }

        var card = combatState.CreateCard(canonical, Owner);
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<FighterSecondWindPower>(),
    ];
}
