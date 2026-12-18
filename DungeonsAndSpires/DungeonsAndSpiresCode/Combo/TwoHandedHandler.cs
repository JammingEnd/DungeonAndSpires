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
        var card = cardPlay.Card;
        var creature = cardPlay.Player.Creature;
        bool isTwoHanded = card is MartialWeaponCard martial && martial.IsTwoHanded;
        var current = creature.Powers.OfType<TwoHandedPower>().FirstOrDefault();
        var switchPower = creature.GetPower<SwitchPower>();

        // Consecutive two-handed card → combo +1.
        if (isTwoHanded && current != null)
        {
            int combo = await PowerCmd.ModifyAmount(choiceContext, current, 1, creature, cardPlay.Card);
            await FireCombo(choiceContext, creature, combo);
            return;
        }

        // First two-handed card → start a new combo.
        if (isTwoHanded && current == null)
        {
            await PowerCmd.Apply<TwoHandedPower>(choiceContext, creature, 1, creature, cardPlay.Card);
            return;
        }

        // Non-two-handed card: Switch keeps the combo; otherwise lose it.
        if (current != null)
        {
            if (switchPower != null)
            {
                await PowerCmd.ModifyAmount(choiceContext, switchPower, -1, null, null);
            }
            else
            {
                await PowerCmd.Remove(current);
            }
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
