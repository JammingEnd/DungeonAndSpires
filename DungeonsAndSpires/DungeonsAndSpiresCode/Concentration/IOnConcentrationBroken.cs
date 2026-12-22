using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration;

public interface IOnConcentrationBroken
{
  Task OnConcentrationBroken(PlayerChoiceContext ctx, SpellOrbModel model);
}