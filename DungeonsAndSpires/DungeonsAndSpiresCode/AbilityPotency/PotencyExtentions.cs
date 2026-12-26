using MegaCrit.Sts2.Core.Entities.Players;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;

public static class PotencyExtentions
{
    public static PotencyState? GetPotencyState(this PlayerCombatState state)
    {
        return PotencyField.State[state];
    }

    public static int GetPotency(this PlayerCombatState state)
    {
        var potency = state.GetPotencyState();
        if (potency == null)
        {
            return 0;
        }

        int current = potency.Current;

        // Passive potency modifiers (e.g. Maelstrom: +Amount per Concentration).
        // ModifyPotencyGain returns the modified total (original + modifiers), so assign, don't add.
        var owner = potency.Owner;
        var combatState = owner?.Creature.CombatState;
        if (owner != null && combatState != null)
        {
            current = (int)PotencyHook.ModifyPotencyGain(combatState, owner, current, null, out _);
        }

        return current;
    }
}
