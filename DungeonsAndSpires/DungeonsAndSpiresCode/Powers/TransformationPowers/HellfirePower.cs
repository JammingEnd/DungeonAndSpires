using BaseLib.Hooks;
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

// deals Amount damage each turn; converts 1 Frostbite + 2 Hellfire into 1 energy next turn
public class HellfirePower : DungeonsAndSpiresPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    public int CalculateTotalDamageNextTurn()
    {
        Decimal totalDamageNextTurn = 0M;
        Decimal num2 = CreatureCmd.GetDamageResultsPreview(
            Owner.CombatState.RunState, Owner.CombatState, 
            Owner, 
            Hook.ModifyDamage(Owner.CombatState.RunState, Owner.CombatState, Owner, null, Amount, ValueProp.Unblockable | ValueProp.Unpowered, null, null, ModifyDamageHookType.All, CardPreviewMode.None, out IEnumerable<AbstractModel> _), ValueProp.Unblockable | ValueProp.Unpowered, null, null, DamagePreviewTiming.Poison).Sum((Func<DamageResult, int>) (d => d.TotalDamage + d.OverkillDamage));
        return (int) totalDamageNextTurn;
    }

    public override IEnumerable<HealthBarForecastSegment> GetHealthBarForecastSegments(HealthBarForecastContext context)
    {
        return [new HealthBarForecastSegment(Amount, Color.FromHtml("#990606"), HealthBarForecastDirection.FromRight)];
    }

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner))
            return;
        await Trigger();
    }
    public async Task Trigger()
    {
        await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), Owner, Amount, ValueProp.Unblockable | ValueProp.Unpowered, null, null);

        var frostbitePower = Owner.GetPower<FrostbitePower>();
        int frostbite = frostbitePower?.Amount ?? 0;
        if (frostbite > 0)
        {
            int energy = Math.Min(frostbite, Amount / 2);
            if (energy > 0)
            {
                var applier = Applier;
                if (applier != null && applier.IsPlayer)
                {
                    await PowerCmd.Apply<EnergyNextTurnPower>(new ThrowingPlayerChoiceContext(), applier, energy, applier, null);
                }
                await PowerCmd.ModifyAmount(new ThrowingPlayerChoiceContext(), frostbitePower, -energy, null, null);
                await PowerCmd.ModifyAmount(new ThrowingPlayerChoiceContext(), this, -energy * 2, null, null);
            }
        }
    }
}