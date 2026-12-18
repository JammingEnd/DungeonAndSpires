using BaseLib.Hooks;
using DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers.TransformationPowers;

// deal damage when hit, triggers an additional time for each potency you have
// on turn end, lose amount equal to twice your potency
public class EmaciatePower : DungeonsAndSpiresPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;

    private int _triggerAmount => 1 + Applier.Player.PlayerCombatState.GetPotency();
    
    public override IEnumerable<HealthBarForecastSegment> GetHealthBarForecastSegments(HealthBarForecastContext context)
    {
        return [new HealthBarForecastSegment(CalculateTotalDamageNextTurn(), Color.FromHtml("#5db302"), HealthBarForecastDirection.FromRight)];
    }
    
    public int CalculateTotalDamageNextTurn()
    {
        Decimal totalDamageNextTurn = 0M;
        int num1 = Math.Min(Amount, _triggerAmount);
        for (int index = 0; index < num1; ++index)
        {
            Decimal num2 = CreatureCmd.GetDamageResultsPreview(
                Owner.CombatState.RunState, Owner.CombatState, 
                Owner, 
                Hook.ModifyDamage(Owner.CombatState.RunState, Owner.CombatState, 
                    Owner, 
                    null, Amount - index, 
                    ValueProp.Unblockable | ValueProp.Unpowered, 
                    null, 
                    null, 
                    ModifyDamageHookType.All, 
                    CardPreviewMode.None, 
                    out IEnumerable<AbstractModel> _), 
                ValueProp.Unblockable | ValueProp.Unpowered, 
                null, 
                null, 
                DamagePreviewTiming.Immediate).Sum(d => d.TotalDamage + d.OverkillDamage);
            totalDamageNextTurn += num2;
        }
        return (int) totalDamageNextTurn;
    }

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if(dealer != Applier || target != Owner)
            return;
        if(cardSource == null)
            return;
        for (int i = 0; i < _triggerAmount; i++)
        {
            await CreatureCmd.Damage(choiceContext, Owner, Amount, ValueProp.Unblockable | ValueProp.Unpowered, null);
            await PowerCmd.Decrement(this);
        }
    }

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == CombatSide.Enemy)
        {
            await PowerCmd.ModifyAmount(null, this, -(_triggerAmount * 2), null, null);
        }
    }
}