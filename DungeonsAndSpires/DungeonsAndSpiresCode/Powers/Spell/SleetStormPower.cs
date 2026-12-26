using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class SleetStormPower : DungeonsAndSpiresPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
        {
            return;
        }
        await PowerCmd.Apply<FrostbitePower>(choiceContext, CombatState.HittableEnemies, 2, Owner, null);
        var totalFrostbite = 0;
        foreach (var creature in CombatState.HittableEnemies)
        {
            totalFrostbite += creature.GetPowerAmount<FrostbitePower>();
        }

        await CreatureCmd.GainBlock(Owner, totalFrostbite, ValueProp.Unpowered, null);
        await PowerCmd.Decrement(this);
    }
}