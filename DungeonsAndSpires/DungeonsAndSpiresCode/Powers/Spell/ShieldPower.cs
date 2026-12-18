using DungeonsAndSpires.DungeonsAndSpiresCode.Concentration;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class ShieldPower : DungeonsAndSpiresPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player)
        {
            return;
        }

        var orbQueue = Owner.Player?.PlayerCombatState?.OrbQueue;
        int orbCount = orbQueue?.Orbs.OfType<SpellOrbModel>().Count() ?? 0;
        if (orbCount <= 0)
        {
            return;
        }

        await CreatureCmd.GainBlock(Owner, Amount * orbCount, ValueProp.Unpowered, null);
    }
}
