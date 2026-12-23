using DungeonsAndSpires.DungeonsAndSpiresCode.Concentration;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class ModifyMemoryPower : DungeonsAndSpiresPower, IOnConcentrationBroken
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;


    public async Task OnConcentrationBroken(PlayerChoiceContext ctx, SpellOrbModel model)
    {
        if (model.Owner == Owner.Player)
        {
            await PowerCmd.Apply<ModifyMemoryStrengthPower>(ctx, Owner.CombatState.HittableEnemies, Amount, Owner, null);
        }
    }
}