using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class WallOfIcePower : DungeonsAndSpiresPower, IOnReverberationTrigger
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;


    public async Task OnReverberationTriggered(PlayerChoiceContext choiceContext, Creature owner, Creature target)
    {
        await PowerCmd.Apply<WallOfIceStrengthPower>(choiceContext, target, Amount, owner, null);
        await PowerCmd.Apply<FrostbitePower>(choiceContext, target, Amount, owner, null);
    }
}