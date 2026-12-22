using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;
using DungeonsAndSpires.DungeonsAndSpiresCode.Extensions;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;


public class SpiritOfDeath() : SpellCard(4, 2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override Dictionary<string, (int step, int mult)> PotencyVars => new()
    {
        { "Damage", (1, 2) },
        {"Transform", (1,1) }
    };

    protected override IEnumerable<DynamicVar> CardVars =>
    [
        new DamageVar(15, ValueProp.Unpowered),
        new IntVar("orbTurns", 3)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars["Damage"].GetCalculatedValue()).FromCard(this, cardPlay).Targeting(cardPlay.Target).Execute(choiceContext);

        int orbAmount = DynamicVars["TransformBase"].IntValue;
        var orb = (SpiritOfDeathOrb)ModelDb.Orb<SpiritOfDeathOrb>().ToMutable();
        await orb.SetValue(this,DynamicVars["orbTurns"].IntValue, orbAmount, orbAmount);
        await OrbCmd.Channel(choiceContext, orb, Owner);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CoreKeywords.Potent),
        HoverTipFactory.FromKeyword(CoreKeywords.Concentration),
        HoverTipFactory.FromOrb<SanctuaryOrb>(),
    ];

    protected override void OnUpgrade()
    {
        AddKeyword(CoreKeywords.Ritual);
    }
}