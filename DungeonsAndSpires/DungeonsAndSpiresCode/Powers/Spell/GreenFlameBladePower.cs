using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class GreenFlameBladePower : DungeonsAndSpiresPower
{
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        // Only react to debuffs on THIS power's owner. Copying a debuff to another enemy fires
        // AfterPowerAmountChanged again; without this guard it re-copies itself into an infinite loop.
        if (power.Owner != Owner)
        {
            return;
        }
        if (power.Type == PowerType.Debuff && power.Id != Id)
        {
            if (amount > 0)
            {
                var enemies = CombatState.HittableEnemies.Where(e => e != Owner);
                foreach (var e in enemies)
                {
                    PowerModel instanceForStacking = PowerCmd.FindExistingInstanceForStacking(power, e, applier);
                    if (instanceForStacking != null)
                    {
                        int num = await PowerCmd.ModifyAmount(choiceContext, instanceForStacking, amount, applier, null);
                    }
                    else
                        await PowerCmd.Apply(choiceContext, (PowerModel) power.ClonePreservingMutability(), e, amount, applier, null);
                }
            }
        }
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        await PowerCmd.Decrement(this);
    }

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
}