using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration;

public static class SpellOrbHooks
{
    public static async Task OnChanged(ICombatState combatState, PlayerChoiceContext choiceContext, SpellOrbModel orb)
    {
        foreach (var model in combatState.IterateHookListeners().OfType<IOnConcentrationBroken>())
        {
            var abstractModel = (AbstractModel)(object)model;
            choiceContext.PushModel(abstractModel);
            await model.OnConcentrationBroken(choiceContext, orb);
            abstractModel.InvokeExecutionFinished();
            choiceContext.PopModel(abstractModel);
        }
    }
}