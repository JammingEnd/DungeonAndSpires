using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Relics;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Character.Mechanics.OtherworldyPatron.Items;

[Pool(typeof(WarlockRelicPool))]
public class AgonizingBlastRelic : DungeonsAndSpiresRelic
{
    public override RelicRarity Rarity => RelicRarity.None;
}