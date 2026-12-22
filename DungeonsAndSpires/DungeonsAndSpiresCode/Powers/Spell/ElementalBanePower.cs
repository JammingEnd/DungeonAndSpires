using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class ElementalBanePower : DungeonsAndSpiresPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if(cardPlay.Player != Owner.Player) return;
        if(cardPlay.Card.Type != CardType.Attack || !cardPlay.Card.Keywords.Contains(CoreKeywords.Fire)) return;

        await PowerCmd.Apply<Reverberation>(choiceContext, cardPlay.Target, 1, Owner, null);
        await PowerCmd.Decrement(this);
    }
}