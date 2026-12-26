using DungeonsAndSpires.DungeonsAndSpiresCode.Extensions;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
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

public class PrismaticFormPower : DungeonsAndSpiresPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if(dealer != Owner) return;
        if(cardSource == null)  return;
        if (!Owner.CombatState.GetOpponentsOf(Owner).Contains(target)) return;

        if (cardSource.Keywords.Contains(CoreKeywords.Fire))
        {
            await SpellslotsCmd.RestoreHighestMissingSlots(choiceContext, Owner.Player, Amount);
        }
        if (cardSource.Keywords.Contains(CoreKeywords.Lightning))
        {
            await PowerCmd.Apply<ShockedPower>(choiceContext, target, Amount, Owner, cardSource);
        }
        if (cardSource.Keywords.Contains(CoreKeywords.Thunder))
        {
            await PowerCmd.Apply<Reverberation>(choiceContext, target, Amount, Owner, cardSource);
        }
        if (cardSource.Keywords.Contains(CoreKeywords.Cold))
        {
            await PowerCmd.Apply<FrostbitePower>(choiceContext, target, Amount, Owner, cardSource);
        }
    }

    public override Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if (card.Owner.Creature == Owner)
        {
            if (card.Type == CardType.Attack)
            {
                var types = card.Keywords.GetMissingElements();
                CardKeyword newType = Owner.Player.RunState.Rng.CombatCardGeneration.NextItem(types);
                card.AddKeyword(newType);
            }
        }
        return Task.CompletedTask;
    }
}