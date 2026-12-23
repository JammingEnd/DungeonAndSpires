using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;

/// <summary>
/// Add a flat bonus to the amount of Ability Potency gained.
/// Implement this on a power or relic to modify potency gain, like ModifyDamageAdditive modifies damage.
/// </summary>
public interface IModifyPotencyAdditive
{
    decimal ModifyPotencyAdditive(Player player, decimal amount, CardModel? cardSource);
}
