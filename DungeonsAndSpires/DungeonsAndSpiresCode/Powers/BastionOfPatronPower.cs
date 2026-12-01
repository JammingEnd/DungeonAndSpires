using DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;


public class BastionOfPatronPower : DungeonsAndSpiresPower, IOnPotencyGained
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public async Task OnPotencyGained(PlayerChoiceContext choiceContext, Player player, int amount)
    {
        if (amount > 0)
        {
            await PotencyCmd.Add(choiceContext, player, Amount, false);
        }
    }
}