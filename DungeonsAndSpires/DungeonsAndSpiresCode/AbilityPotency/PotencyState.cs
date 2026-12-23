using MegaCrit.Sts2.Core.Entities.Players;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;

public class PotencyState
{
    public int Current { get; set; }
    public int Temp { get; set; }

    /// <summary>
    /// The player this potency belongs to, used to resolve passive potency modifiers (IModifyPotencyAdditive).
    /// </summary>
    public Player? Owner { get; }

    public PotencyState(Player? owner = null)
    {
        Owner = owner;
    }
}
