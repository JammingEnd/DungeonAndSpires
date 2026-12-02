using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class EmpowerPatronPower : DungeonsAndSpiresPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public static event Action<Player>? OnChanged;
    private int _overflow;
    public override int DisplayAmount => Amount + _overflow;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Player != Owner.Player)
        {
            return;
        }
        if (Amount >= 9)
        {
            _overflow++;
            InvokeDisplayAmountChanged();
            return;
        }

        await PowerCmd.Apply<EmpowerPatronPower>(choiceContext, Owner, 1, Owner, cardPlay.Card);
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player)
        {
            if (_overflow > 0)
            {
                await PlayerCmd.GainEnergy(_overflow, Owner.Player);
                await CardPileCmd.Draw(choiceContext, _overflow, Owner.Player);
            }
            
            SetAmount(1);
            _overflow = 0;
            OnChanged?.Invoke(player);
            InvokeDisplayAmountChanged();
        }
    }

    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power == this)
        {
            OnChanged?.Invoke(Owner.Player);
        }
        return Task.CompletedTask;
    }
}
