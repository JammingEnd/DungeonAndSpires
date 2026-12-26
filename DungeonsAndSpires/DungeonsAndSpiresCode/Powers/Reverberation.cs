using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;
using DungeonsAndSpires.DungeonsAndSpiresCode.CombatHistoryEntries;
using DungeonsAndSpires.DungeonsAndSpiresCode.Extensions;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class Reverberation : DungeonsAndSpiresPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;

    private const int _threshold = 4;
    private bool _wasBladeHit = false;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10, ValueProp.Unpowered), new IntVar("hits", 4)];

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target,
        DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || cardSource == null)
        {
            return;
        }

        if (cardSource is BladeOfDisaster)
        {
            _wasBladeHit = true;
        }
        else
        {
            _wasBladeHit = false;
        }

        if (cardSource.Keywords.Contains(CoreKeywords.Thunder) || cardSource.Keywords.Contains(CoreKeywords.Prismatic))
        {
            await PowerCmd.ModifyAmount(choiceContext, this, 1, null, cardSource);
        }
        await Trigger(choiceContext);
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if(power != this)
            return;
        await Trigger(choiceContext);
    }

    public async Task Trigger(PlayerChoiceContext ctx, bool manual = false)
    {
        if (Amount >= DynamicVars["hits"].IntValue || manual)
        {
            await PowerCmd.Apply<WeakPower>(ctx, Owner, 2, Applier, null);

            var enemies = CombatState.HittableEnemies;
            if(enemies.Count > 0) await CreatureCmd.Damage(ctx, enemies, DynamicVars.Damage.IntValue, ValueProp.Unpowered, null);
            
            CombatManager.Instance.History.Record(Owner.CombatState,
                new ReverbTriggeredEntry(Owner, Owner.CombatState.RoundNumber, Owner.CombatState.CurrentSide,
                    CombatManager.Instance.History, Owner.CombatState.Players));


            await ReverberationHook.OnReverberationTrigger(CombatState, ctx, Applier, Owner);
            int decrease = _wasBladeHit ? Amount -1 : Amount;
            await PowerCmd.ModifyAmount(ctx, this, -decrease, null, null);
        }
    }
}

public static class ReverberationHook
{
    /// <param name="combatState"></param>
    /// <param name="choiceContext"></param>
    /// <param name="owner">The Applier of the Power, AKA the player</param>
    /// <param name="target">The Creature the Reverb is triggered on</param>
    public static async Task OnReverberationTrigger(ICombatState combatState, PlayerChoiceContext choiceContext, Creature owner, Creature target)
    {
        foreach (var model in combatState.IterateHookListeners().OfType<IOnReverberationTrigger>())
        {
            var abstractModel = (AbstractModel)(object)model;
            choiceContext.PushModel(abstractModel);
            await model.OnReverberationTriggered(choiceContext, owner, target);
            abstractModel.InvokeExecutionFinished();
            choiceContext.PopModel(abstractModel);
        }
    }
}

public interface IOnReverberationTrigger
{
    /// <param name="choiceContext"></param>
    /// <param name="owner">The Applier of the Power, AKA the player</param>
    /// <param name="target">The Creature the Reverb is triggered on</param>
    public Task OnReverberationTriggered(PlayerChoiceContext choiceContext, Creature owner, Creature target);
}

