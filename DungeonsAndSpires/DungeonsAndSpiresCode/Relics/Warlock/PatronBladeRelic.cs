using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Relics.Warlock;
// Playing weapon cards stores a Queue of potency equal to their energy cost, capping out at 4 
[Pool(typeof(WarlockRelicPool))]
public class PatronBladeRelic : DungeonsAndSpiresRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    
    private Queue<int> _potencyQueue = new Queue<int>(4);
    private int _amount;

    public override int DisplayAmount => _amount;
    public override bool ShowCounter => true;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if(cardPlay.Player != Owner)
            return;
        if(cardPlay.Card is SpellCard)
            return;
        
        await PotencyCmd.Remove(choiceContext, Owner, _amount);
        EnqueuDequeu(cardPlay.Card.EnergyCost.Canonical);
        this.InvokeDisplayAmountChanged();
        await PotencyCmd.Add(choiceContext, Owner, _amount, false);

    }

    void EnqueuDequeu(int amount)
    {
        if(_potencyQueue.Count == _potencyQueue.Capacity)
           _amount -= _potencyQueue.Dequeue();
        _amount += amount;
        _potencyQueue.Enqueue(amount);
    }
}