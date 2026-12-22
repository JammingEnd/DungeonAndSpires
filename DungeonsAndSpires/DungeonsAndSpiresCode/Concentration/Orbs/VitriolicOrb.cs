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

    public override Color _orbColor => new Color(0.3f, 0.83f, 0.1f);

    public override async Task Passive(PlayerChoiceContext choiceContext, Creature? target)
    {
        var enemies = CombatState.GetOpponentsOf(Owner.Creature)
            .Where(e => e.IsHittable).ToList();
        foreach (var enemy in enemies)
        {
            var vuln = enemy.GetPower<VulnerablePower>();
            if(vuln == null)
                return;
            int max = Math.Min(vuln.Amount, (int)PassiveVal);
            
            await PowerCmd.Apply<WeakPower>(choiceContext, enemy, max, Owner.Creature, _assignedCard);
        }
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ..base.ExtraHoverTips,
        HoverTipFactory.FromPower<VulnerablePower>(),
        HoverTipFactory.FromPower<WeakPower>(),
    ];
}