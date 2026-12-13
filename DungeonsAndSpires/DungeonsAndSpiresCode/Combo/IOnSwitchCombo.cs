using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Combo;

/// <summary>
/// Fired after a two-handed weapon's combo increases 
/// </summary>
public interface IOnSwitchCombo
{
    Task OnSwitchCombo(PlayerChoiceContext choiceContext, int combo);
}
