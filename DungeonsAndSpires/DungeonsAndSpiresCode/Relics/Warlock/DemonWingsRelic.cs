using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Relics.Warlock;

// Empower Patron can Overflow, granting Energy and draw equal to the overflown amount on the next turn.
[Pool(typeof(WarlockRelicPool))]
public class DemonWingsRelic : DungeonsAndSpiresRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
}