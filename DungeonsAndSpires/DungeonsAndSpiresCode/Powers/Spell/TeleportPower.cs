using DungeonsAndSpires.DungeonsAndSpiresCode.SpellSlots;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class TeleportPower : DungeonsAndSpiresPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    private CardModel _model;
    public void SetModel(CardModel model) => _model = model;
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if(cardPlay.Player != Owner.Player) return;
        if(cardPlay.Card == _model) return;
        if (cardPlay.Target != null)
        {
            await PowerCmd.Apply<PlaneshiftPower>(choiceContext, cardPlay.Target, 1, Owner, null);
        }

        if (cardPlay.Card.Type == CardType.Skill)
        {
            int amount = Owner.Player.MaxEnergy;
            await PlayerCmd.GainEnergy(amount, Owner.Player);
        }
        if (cardPlay.Card.Type == CardType.Power)
        {
            await SpellslotsCmd.RestoreHighestMissingSlots(choiceContext, Owner.Player, 3);
        }

        await PowerCmd.Decrement(this);
    }
}