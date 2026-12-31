using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class PsychicLancePower : DungeonsAndSpiresPower, IOnReverberationTrigger
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public async Task OnReverberationTriggered(PlayerChoiceContext choiceContext, Creature owner, Creature target)
    {
        if (owner == Owner)
        {
           await PlayerCmd.GainEnergy(Amount, Owner.Player);
        }
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        await PowerCmd.Remove(this);
    }
}