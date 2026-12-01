using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
public class HexMarkPower : DungeonsAndSpiresPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented,
        float deathAnimLength)
    {
        if (creature.GetPower(this.Id) != null)
        {
            var newTarget = Applier.Player.RunState.Rng.CombatTargets.NextItem(Applier.CombatState.HittableEnemies);
            if (newTarget != null)
            {
                await PowerCmd.Apply<HexMarkPower>(choiceContext, newTarget, 1, Applier, null);
            }
        }
    }
}