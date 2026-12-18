using DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers.TransformationPowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Transform;

public static class PowerTransformExtensions
{
    public static async Task TransformTo<T>(this Creature creature, PlayerChoiceContext ctx, Creature applier, CardModel card, int applied, int consumed, PowerModel powerIfNone = null) where T : PowerModel
    {
        if(creature == null)
            return;

        PowerModel onCreature = null; 
        if (powerIfNone != null)
        {
            onCreature = creature.GetPowerById(powerIfNone.Id);
            if (onCreature != null && onCreature.Amount >= consumed)
            {
                await PowerCmd.Apply<T>(ctx, creature, applied, applier, card);
                await PowerCmd.ModifyAmount(ctx, onCreature, -consumed, applier, card);
            }
        }
        else if (typeof(T) == typeof(HellfirePower))
        {
            onCreature = creature.GetPower<PoisonPower>();
            if (onCreature != null && onCreature.Amount >= consumed)
            {
                await PowerCmd.Apply<T>(ctx, creature, applied, applier, card);
                await PowerCmd.ModifyAmount(ctx, onCreature, -consumed, applier, card);
            }
        }
        else if (typeof(T) == typeof(EmaciatePower))
        {
            onCreature = creature.GetPower<PoisonPower>();
            var onCreatureExtra = creature.GetPower<ShockedPower>();
            if (onCreature != null && onCreature.Amount >= consumed && onCreatureExtra.Amount >= consumed)
            {
                await PowerCmd.Apply<T>(ctx, creature, applied, applier, card);
                await PowerCmd.ModifyAmount(ctx, onCreature, -consumed, applier, card);
                await PowerCmd.ModifyAmount(ctx, onCreatureExtra, -consumed, applier, card);
            }
        }
        else if (typeof(T) == typeof(CrumblePower))
        {
            onCreature = creature.GetPower<WeakPower>();
            if (onCreature != null && onCreature.Amount >= consumed)
            {
                await PowerCmd.Apply<T>(ctx, creature, applied, applier, card);
                await PowerCmd.ModifyAmount(ctx, onCreature, -consumed, applier, card);
            }
        }
        else if (typeof(T) == typeof(MaroonedPower))
        {
            onCreature = creature.GetPower<VulnerablePower>();
            if (onCreature != null && onCreature.Amount >= consumed)
            {
                await PowerCmd.Apply<T>(ctx, creature, applied, applier, card);
                await PowerCmd.ModifyAmount(ctx, onCreature, -consumed, applier, card);
            }
        }
        else if (typeof(T) == typeof(EnfeebledPower))
        {
            onCreature = creature.GetPower<FrailPower>();
            if (onCreature != null && onCreature.Amount >= consumed)
            {
                await PowerCmd.Apply<T>(ctx, creature, applied, applier, card);
                await PowerCmd.ModifyAmount(ctx, onCreature, -consumed, applier, card);
            }
        }
        else if (typeof(T) == typeof(ExposedPower))
        {
            onCreature = creature.GetPower<EnfeebledPower>();
            if (onCreature != null && onCreature.Amount >= consumed)
            {
                await PowerCmd.Apply<T>(ctx, creature, applied, applier, card);
                await PowerCmd.ModifyAmount(ctx, onCreature, -consumed, applier, card);
            }
        }
    }
}
