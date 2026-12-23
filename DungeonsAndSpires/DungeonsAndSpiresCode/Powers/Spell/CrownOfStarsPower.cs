using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;
using DungeonsAndSpires.DungeonsAndSpiresCode.Concentration;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class CrownOfStarsPower : DungeonsAndSpiresPower, IOnConcentrationBroken
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private bool _giveUpgraded;

    public void IsUpgraded(bool giveUpgraded)
    {
        _giveUpgraded = giveUpgraded;
    }
    
    public async Task OnConcentrationBroken(PlayerChoiceContext ctx, SpellOrbModel model)
    {
        for (int i = 0; i < Amount; i++)
        {
            var strike = CombatState.CreateCard(ModelDb.Card<StarStrike>(), Owner.Player);
            if (_giveUpgraded)
            {
                strike.UpgradeInternal();
            }
            await CardPileCmd.AddGeneratedCardToCombat(strike, PileType.Hand, Owner.Player);
        }
    }
}