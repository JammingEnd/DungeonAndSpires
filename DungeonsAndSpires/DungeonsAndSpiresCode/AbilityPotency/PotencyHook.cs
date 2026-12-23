using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;

public static class PotencyHook
{
    public static async Task OnGained(ICombatState combatState, PlayerChoiceContext choiceContext, Player player,
        int amount)
    {
        foreach (var model in combatState.IterateHookListeners().OfType<IOnPotencyGained>())
        {
            var abstractModel = (AbstractModel)(object)model;
            choiceContext.PushModel(abstractModel);
            await model.OnPotencyGained(choiceContext, player, amount);
            abstractModel.InvokeExecutionFinished();
            choiceContext.PopModel(abstractModel);
        }
    }

    public static async Task OnChanged(ICombatState combatState, PlayerChoiceContext choiceContext, Player player,
        int current, int currentAfterChange)
    {
        foreach (var model in combatState.IterateHookListeners().OfType<IOnPotencyChanged>())
        {
            var abstractModel = (AbstractModel)(object)model;
            choiceContext.PushModel(abstractModel);
            await model.OnPotencyChanged(choiceContext, player, current, currentAfterChange);
            abstractModel.InvokeExecutionFinished();
            choiceContext.PopModel(abstractModel);
        }
    }

    public static decimal ModifyPotencyGain(ICombatState combatState, Player player, decimal originalAmount,
        CardModel? cardSource,
        out IEnumerable<AbstractModel> modifiers)
    {
        var list = new List<AbstractModel>();
        decimal amount = originalAmount;
        foreach (var model in combatState.IterateHookListeners())
        {
            if (model is not IModifyPotencyAdditive modifier)
            {
                continue;
            }
            decimal bonus = modifier.ModifyPotencyAdditive(player, amount, cardSource);
            amount += bonus;
            if (bonus != 0m)
            {
                list.Add(model);
            }
        }
        modifiers = list;
        return amount;
    }
}