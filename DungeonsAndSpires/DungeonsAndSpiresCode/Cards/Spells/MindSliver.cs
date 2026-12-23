using BaseLib.Extensions;
using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Extensions;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;

public class MindSliver() : SpellCard(1, 1, CardType.Attack, CardRarity.Common, TargetType.RandomEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CoreKeywords.Thunder];

    public override Dictionary<string, (int step, int mult)> PotencyVars => new()
    {
        { "Damage", (2, 1) }
    };

    protected override IEnumerable<DynamicVar> CardVars =>
    [
        new DamageVar(2, ValueProp.Unpowered),
        new HitCountVar(3)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars["Damage"].GetCalculatedValue()).WithValueProp(ValueProp.Unpowered).WithHitCount(DynamicVars.HitCount.IntValue).FromCard(this, cardPlay)
            .TargetingRandomOpponents(CombatState).Execute(choiceContext);
        await OrbCmd.EvokeLast(choiceContext, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.HitCount.UpgradeValueBy(1);
    }
}