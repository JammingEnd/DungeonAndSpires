using DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;
using DungeonsAndSpires.DungeonsAndSpiresCode.Concentration;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class MaelstromPower : DungeonsAndSpiresPower, IModifyPotencyAdditive
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public decimal ModifyPotencyAdditive(Player player, decimal amount, CardModel? cardSource)
    {
        if (player != Owner.Player)
        {
            return 0m;
        }

        int concentrations = player.PlayerCombatState?.OrbQueue.Orbs.OfType<SpellOrbModel>().Count() ?? 0;
        return Amount * concentrations;
    }

    public override Task AfterOrbChanneled(PlayerChoiceContext choiceContext, Player player, OrbModel orb)
    {
        if (orb is SpellOrbModel && orb.Owner == Owner.Player)
        {
            PotencyCmd.NotifyChanged(Owner.Player);
        }
        return Task.CompletedTask;
    }

    public override Task AfterOrbEvoked(PlayerChoiceContext choiceContext, OrbModel orb, IEnumerable<Creature> targets)
    {
        if (orb is SpellOrbModel && orb.Owner == Owner.Player)
        {
            PotencyCmd.NotifyChanged(Owner.Player);
        }
        return Task.CompletedTask;
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        if (oldOwner.Player != null)
        {
            PotencyCmd.NotifyChanged(oldOwner.Player);
        }
        return Task.CompletedTask;
    }
}
