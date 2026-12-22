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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;


public class VitriolicSphere() : SpellCard(6, 2, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
{
    public override Dictionary<string, (int step, int mult)> PotencyVars => new()
    {
        { "Damage", (4, 5) },
        { "Vulnerable", (4, 2) },
        {"Transform", (1,1)}
    };

    protected override IEnumerable<DynamicVar> CardVars =>
    [
        new PowerVar<VulnerablePower>("Vulnerable", 3),
        new IntVar("Damage", 10),
        new IntVar("Transform", 5),
        new IntVar("orbTurns", 2)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var enemies = CombatState!.HittableEnemies.ToArray();
        await DamageCmd.Attack(DynamicVars["Damage"].GetCalculatedValue()).FromCard(this, cardPlay).TargetingAllOpponents(CombatState).Execute(choiceContext);
        await PowerCmd.Apply<VulnerablePower>(choiceContext, enemies, DynamicVars["Vulnerable"].IntValue, Owner.Creature, this);
        
        int orbAmount = DynamicVars["TransformBase"].IntValue;
        var orb = (VitriolicOrb)ModelDb.Orb<VitriolicOrb>().ToMutable();
        await orb.SetValue(this,DynamicVars["orbTurns"].IntValue, orbAmount, orbAmount);
        await OrbCmd.Channel(choiceContext, orb, Owner);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CoreKeywords.Potent),
        HoverTipFactory.FromKeyword(CoreKeywords.Concentration),
        HoverTipFactory.FromOrb<VitriolicOrb>(),
        HoverTipFactory.FromPower<VulnerablePower>()
    ];

    protected override void OnUpgrade()
    {
        DynamicVars["VulnerableBase"].UpgradeValueBy(2m);
        DynamicVars["VulnerableExtra"].UpgradeValueBy(1m);
        DynamicVars["DamageBase"].UpgradeValueBy(4m);
        DynamicVars["DamageExtra"].UpgradeValueBy(2m);
    }
}