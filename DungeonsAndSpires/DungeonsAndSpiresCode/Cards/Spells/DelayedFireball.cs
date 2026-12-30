using BaseLib.Abstracts;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;
using DungeonsAndSpires.DungeonsAndSpiresCode.Extensions;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;


public class DelayedFireball() : SpellCard(8, 3, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CoreKeywords.Fire
    ];

    protected override IEnumerable<DynamicVar> CardVars =>
    [
        new DamageVar(7, ValueProp.Move),
        new IntVar("orbTurns", 3)
       
    ];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        decimal total = DynamicVars.Damage.IntValue;
        await DamageCmd.Attack(total).FromCard(this, cardPlay).Targeting(cardPlay.Target).Execute(choiceContext);
        
        // index = 2 -> playcount = 3
        if(cardPlay.PlayCount - 1 != cardPlay.PlayIndex) return;
        
        var orb = (DelayedFireballOrb)ModelDb.Orb<DelayedFireballOrb>().ToMutable();
        orb.SetValue(this, DynamicVars["orbTurns"].IntValue, DynamicVars.Damage.BaseValue, 0);
        await OrbCmd.Channel(choiceContext, orb, Owner);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromOrb<DelayedFireballOrb>(),
        HoverTipFactory.FromKeyword(CoreKeywords.Concentration),
        HoverTipFactory.FromKeyword(CoreKeywords.Potent),
    ];

    protected override void OnUpgrade()
    {
        DynamicVars["orbTurns"].UpgradeValueBy(2);
    }
}