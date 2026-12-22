using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;
using DungeonsAndSpires.DungeonsAndSpiresCode.Extensions;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;


public class CharmMonster() : SpellCard(1, 2, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    public override Dictionary<string, (int step, int mult)> PotencyVars => new()
    {
        { "Strength", (4, 2) }
    };

    protected override IEnumerable<DynamicVar> CardVars =>
    [
        new PowerVar<StrengthPower>("Strength", 2),
        new IntVar("orbTurns", 2)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var orb = (CharmOrb)ModelDb.Orb<CharmOrb>().ToMutable();
        await orb.SetValue(this, DynamicVars["orbTurns"].IntValue, DynamicVars["Dexterity"].IntValue, 0);
        await OrbCmd.Channel(choiceContext, orb, Owner);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CoreKeywords.Potent),
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    protected override void OnUpgrade()
    {
        DynamicVars["StrengthBase"].UpgradeValueBy(2m);
        DynamicVars["StrengthExtra"].UpgradeValueBy(2m);
    }
}