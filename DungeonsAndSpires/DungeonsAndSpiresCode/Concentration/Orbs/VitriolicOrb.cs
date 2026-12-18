using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers.TransformationPowers;
using DungeonsAndSpires.DungeonsAndSpiresCode.Transform;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;

public class VitriolicOrb : SpellOrbModel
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
            var vuln = enemy.GetPower<VulnerablePower>();
            int max = Math.Min(vuln.Amount, (int)PassiveVal);

            await enemy.TransformTo<MaroonedPower>(choiceContext, Owner.Creature, _assignedCard, max, max);
            await PowerCmd.Apply<WeakPower>(choiceContext, enemy, max, Owner.Creature, _assignedCard);
        }
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ..base.ExtraHoverTips,
        HoverTipFactory.FromPower<VulnerablePower>(),
        HoverTipFactory.FromPower<MaroonedPower>(),
        HoverTipFactory.FromPower<WeakPower>(),
    ];
}