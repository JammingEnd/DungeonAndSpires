using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;

public class FlameBladeOrb : SpellOrbModel
{
    public override Color DarkenedColor { get; }

    public override async Task BeforeTurnEndOrbTrigger(PlayerChoiceContext choiceContext) =>
        await Passive(choiceContext, null);

    public override bool TryModifyKeywordsInCombat(CardModel card, ISet<CardKeyword> keywords)
    {
        if (card.Owner != Owner) return false;
        if (card is SpellCard || card.Type != CardType.Attack) return false;
        keywords.Add(CoreKeywords.Fire);
        return true;
    }

    public override async Task Passive(PlayerChoiceContext choiceContext, Creature? target)
    {
        _assignedCard.DynamicVars.HitCount.BaseValue++;
    }

    public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext choiceContext)
    {
        var enemies = CombatState.GetOpponentsOf(Owner.Creature)
            .Where(e => e.IsHittable).ToList();
        if (enemies.Count == 0) return enemies;

        foreach (var enemy in enemies)
        {
            var frostbite = enemy.GetPower<FrostbitePower>();
            if (frostbite != null && frostbite.Amount > 0)
            {
                await PowerCmd.Decrement(frostbite);
                await PowerCmd.Apply<Reverberation>(choiceContext, enemy, 1, Owner.Creature, null);
            }
        }

        base.Evoke(choiceContext);
        return enemies;
    }
}