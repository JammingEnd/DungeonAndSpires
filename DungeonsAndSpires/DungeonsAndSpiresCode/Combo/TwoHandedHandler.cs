using BaseLib.Abstracts;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Combo;

public class TwoHandedHandler() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var wanted = (cardPlay.Card as MartialWeaponCard)?.TwoHandedPower;
        var creature = cardPlay.Player.Creature;
        var current = creature.Powers.OfType<TwoHandedPower>().FirstOrDefault();
        var switchPower = creature.GetPower<SwitchPower>();

        // Same types increases combo
        if (current != null && wanted != null && current.Id == wanted.Id)
        {
            int combo = await PowerCmd.ModifyAmount(choiceContext, current, 1, creature, cardPlay.Card);
            await FireCombo(choiceContext, creature, combo);
            return;
        }

        // Different type, with switch present, increased combo, -1 switch
        if (current != null && wanted != null && switchPower != null)
        {
            int carried = current.Amount + 1;
            await PowerCmd.ModifyAmount(choiceContext, switchPower, -1, null, null);
            await PowerCmd.Remove(current);
            await PowerCmd.Apply(choiceContext, (PowerModel)wanted.ToMutable(), creature, carried, creature, cardPlay.Card);
            await FireCombo(choiceContext, creature, carried);
            return;
        }

        // no-twohanded with switch, just reduces switch but keeps combo
        if (current != null && wanted == null && switchPower != null)
        {
            await PowerCmd.ModifyAmount(choiceContext, switchPower, -1, null, null);
            return;
        }

        // other instances lose the combo
        if (current != null)
        {
            await PowerCmd.Remove(current);
        }
        // Apply the initial stack
        if (wanted != null)
        {
            await PowerCmd.Apply(choiceContext, (PowerModel)wanted.ToMutable(), creature, 1, creature, cardPlay.Card);
        }
    }

    private async Task FireCombo(PlayerChoiceContext choiceContext, Creature creature, int combo)
    {
        var combatState = creature.CombatState;
        if (combatState == null)
        {
            return;
        }

        foreach (var model in combatState.IterateHookListeners().OfType<IOnSwitchCombo>())
        {
            var abstractModel = (AbstractModel)(object)model;
            choiceContext.PushModel(abstractModel);
            await model.OnSwitchCombo(choiceContext, combo);
            abstractModel.InvokeExecutionFinished();
            choiceContext.PopModel(abstractModel);
        }
    }
}
