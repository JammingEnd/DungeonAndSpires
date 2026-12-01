using DungeonsAndSpires.DungeonsAndSpiresCode.SpellSlots;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class ShieldOfVoicesPower : DungeonsAndSpiresPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    private CardModel? _cardSource;
    private bool _enemyDied;

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power == this && cardSource != null)
        {
            _cardSource = cardSource;
        }
    }

    public override async Task BeforeDamageReceived(PlayerChoiceContext choiceContext, Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        CardModel? source = _cardSource;
        if (target != Owner || dealer == null || source == null)
        {
            return;
        }
        if (Owner.Block <= 0)
        {
            return;
        }
        if (!props.IsPoweredAttack())
        {
            return;
        }

        await DamageCmd.Attack(Amount).FromCard(source, null).Targeting(dealer).Unpowered().Execute(choiceContext);
    }

    public override Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented, float deathAnimLength)
    {
        if(wasRemovalPrevented)
            return Task.CompletedTask;
        if(creature.Side != CombatSide.Enemy)
            return Task.CompletedTask;
        _enemyDied  = true;
        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner.Block > 0 || _enemyDied)
        {
            await SpellslotsCmd.RestoreHighestMissingSlots(choiceContext, player, Amount);
        }
        
        await PowerCmd.Remove(this);
    }
}