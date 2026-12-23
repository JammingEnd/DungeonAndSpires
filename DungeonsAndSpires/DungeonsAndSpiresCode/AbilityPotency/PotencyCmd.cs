using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;

public static class PotencyCmd
{
    public static event Action<Player>? OnChanged;

    /// <summary>
    /// Fire the OnChanged event without actually changing Current. Used when a passive
    /// potency modifier (IModifyPotencyAdditive) changes, e.g. a Concentration is channeled.
    /// </summary>
    public static void NotifyChanged(Player player)
    {
        OnChanged?.Invoke(player);
    }

    public static async Task Add(PlayerChoiceContext context, Player player, int amount, bool triggerGained = true)
    {
        var state = player.PlayerCombatState?.GetPotencyState();
        if (state == null || amount <= 0)
            return;

        if (CombatManager.Instance.IsOverOrEnding)
            return;

        int before = state.Current;
        state.Current += amount;
        int after = state.Current;

        MainFile.Logger.Info($"Potency gained: +{amount}, current: {after}");

        OnChanged?.Invoke(player);

        var combatState = player.Creature.CombatState;
        if (combatState != null)
        {
            if(triggerGained)
                await PotencyHook.OnGained(combatState, context, player, amount);
            await PotencyHook.OnChanged(combatState, context, player, before, after);
        }
    }

    public static async Task Remove(PlayerChoiceContext context, Player player, int amount)
    {
        var state = player.PlayerCombatState?.GetPotencyState();
        if (state == null || amount <= 0)
            return;

        if (CombatManager.Instance.IsOverOrEnding)
            return;

        int before = state.Current;
        state.Current = Math.Max(0, state.Current - amount);
        int removed = before - state.Current;
        int after = state.Current;

        MainFile.Logger.Info($"Potency lost: -{removed}, current: {after}");

        OnChanged?.Invoke(player);

        var combatState = player.Creature.CombatState;
        if (combatState != null)
            await PotencyHook.OnChanged(combatState, context, player, before, after);
    }

    public static async Task SetTemp(PlayerChoiceContext? context, Player player, int amount)
    {
        var state = player.PlayerCombatState?.GetPotencyState();
        if (state == null || amount == 0)
            return;

        if (CombatManager.Instance.IsOverOrEnding)
            return;
        
        int before = state.Current;
        state.Temp += amount;
        state.Current += amount;
        int after = state.Current;

        MainFile.Logger.Info($"Potency temp: {(amount > 0 ? "+" : "")}{amount}, temp: {state.Temp}, current: {after}");

        OnChanged?.Invoke(player);

        if (context != null)
        {
            var combatState = player.Creature.CombatState;
            if (combatState != null)
            {
                if (amount > 0)
                    await PotencyHook.OnGained(combatState, context, player, amount);
                await PotencyHook.OnChanged(combatState, context, player, before, after);
            }
        }
    }

    // Removes all temporary potency at the end of the turn. 
    public static async Task FlushTurnTemp(PlayerChoiceContext context, Player player)
    {
        var state = player.PlayerCombatState?.GetPotencyState();
        if (state == null || state.Temp == 0)
            return;

        int before = state.Current;
        state.Current -= state.Temp;
        state.Temp = 0;
        int after = state.Current;

        MainFile.Logger.Info($"Potency temp flushed: current {before} -> {after}");

        OnChanged?.Invoke(player);

        var combatState = player.Creature.CombatState;
        if (combatState != null)
        {
            await PotencyHook.OnChanged(combatState, context, player, before, after);
        }
    }

    public static async Task Reset(Player player)
    {
        var state = player.PlayerCombatState?.GetPotencyState();
        if (state == null || state.Temp == 0)
            return;
        state.Current = 0;
        MainFile.Logger.Info($"Potency Reset");
    }
}