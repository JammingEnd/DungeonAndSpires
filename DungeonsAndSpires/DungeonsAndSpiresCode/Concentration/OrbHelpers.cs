using MegaCrit.Sts2.Core.Entities.Players;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration;

public static class OrbHelpers
{
    public static async Task IncreaseDurationRandom(this Player player, int amount = 1)
    {
        var orbs = player.PlayerCombatState.OrbQueue.Orbs.Where(o => o is SpellOrbModel);
        var selected = (SpellOrbModel)player.RunState.Rng.CombatOrbGeneration.NextItem(orbs);
        if (selected != null)
        {
            selected.ModifyDuration(amount);
        }
    }

    public static int GetTotalSpellOrbs(this Player player)
    {
        return player.PlayerCombatState.OrbQueue.Orbs.Where(o => o is SpellOrbModel).Count();
    }
}