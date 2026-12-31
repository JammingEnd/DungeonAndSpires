using DungeonsAndSpires.DungeonsAndSpiresCode.Concentration;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class CureWoundsPower : DungeonsAndSpiresPower, IOnConcentrationBroken
{
    public async Task OnConcentrationBroken(PlayerChoiceContext ctx, SpellOrbModel model)
    {
        await CardPileCmd.Add(model.AssignedCard, PileType.Draw, CardPilePosition.Top);
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}