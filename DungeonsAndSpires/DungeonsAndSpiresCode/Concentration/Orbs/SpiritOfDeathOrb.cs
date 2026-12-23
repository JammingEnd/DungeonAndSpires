using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using Godot;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;

public class SpiritOfDeathOrb : SpellOrbModel
{
    public override Color DarkenedColor { get; }

    public override async Task BeforeTurnEndOrbTrigger(PlayerChoiceContext choiceContext) =>
        await Passive(choiceContext, null);

    public override async Task Passive(PlayerChoiceContext choiceContext, Creature? target)
    {
        await DamageCmd.Attack(PassiveVal).WithHitCount(Owner.PlayerCombatState.ExhaustPile.Cards.Count).TargetingRandomOpponents(CombatState).Execute(choiceContext);
    }
    
    public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext choiceContext)
    {
        var enemies = CombatState.GetOpponentsOf(Owner.Creature)
            .Where(e => e.IsHittable).ToList();
        if (enemies.Count == 0) return enemies;

        var cards = Owner.PlayerCombatState.DrawPile.Cards;
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 0, 1);
        var selected = await CardSelectCmd.FromSimpleGrid(choiceContext, cards, Owner, prefs);
        var card = selected.FirstOrDefault();
        if (card != null)
        {
            CardCmd.Exhaust(choiceContext, card);
        }
        
        return enemies;
    }
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ..base.ExtraHoverTips,
        HoverTipFactory.FromPower<PoisonPower>(),
        HoverTipFactory.FromPower<ShockedPower>(),
    ];
}