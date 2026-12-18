using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers.TransformationPowers;
using DungeonsAndSpires.DungeonsAndSpiresCode.Transform;
using Godot;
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
        var enemies = CombatState.GetOpponentsOf(Owner.Creature)
            .Where(e => e.IsHittable).ToList();
        foreach (var enemy in enemies)
        {
            var poison = enemy.GetPower<PoisonPower>();
            var shock = enemy.GetPower<ShockedPower>();
            int min = Math.Min(poison.Amount, shock.Amount);
            int max = Math.Min(min, (int)PassiveVal);

            await enemy.TransformTo<EmaciatePower>(choiceContext, Owner.Creature, _assignedCard, max, max);
        }
    }
    
    public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext choiceContext)
    {
        var enemies = CombatState.GetOpponentsOf(Owner.Creature)
            .Where(e => e.IsHittable).ToList();
        if (enemies.Count == 0) return enemies;

        await PowerCmd.Apply<PoisonPower>(choiceContext, enemies, 3, Owner.Creature, _assignedCard);
        await PowerCmd.Apply<ShockedPower>(choiceContext, enemies, 3, Owner.Creature, _assignedCard);
        
        return enemies;
    }
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ..base.ExtraHoverTips,
        HoverTipFactory.FromPower<PoisonPower>(),
        HoverTipFactory.FromPower<ShockedPower>(),
        HoverTipFactory.FromPower<EmaciatePower>(),
        
    ];
}