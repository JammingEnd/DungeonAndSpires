using DungeonsAndSpires.DungeonsAndSpiresCode.Concentration;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class CureWoundsPower : DungeonsAndSpiresPower, IOnConcentrationBroken
{
    public async Task OnConcentrationBroken(PlayerChoiceContext ctx, SpellOrbModel model)
    {
        model.SetDuration(2);
        await OrbCmd.Channel(ctx, model, model.Owner);
        await PowerCmd.Decrement(this);
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}