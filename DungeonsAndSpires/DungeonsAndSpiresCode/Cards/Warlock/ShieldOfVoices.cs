using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Extensions;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Warlock;

[Pool(typeof(WarlockCardPool))]
// Gain block, gain thorns (like agathys) regain 2 spellslots if your block did not break or an enemy died
public class ShieldOfVoices() : SpellCard(1, 2, CardType.Skill, CardRarity.Ancient, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CoreKeywords.Cold];

    public override Dictionary<string, (int step, int mult)> PotencyVars => new()
    {
        { "Thorns", (1, 2) }
    };

    protected override IEnumerable<DynamicVar> CardVars =>
    [
        new BlockVar(12, ValueProp.Move),
        new IntVar("Thorns", 5),
        new IntVar("Slots", 2),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block.IntValue, ValueProp.Move, cardPlay);
        await PowerCmd.Apply<ArmorOfAgathysPower>(choiceContext, Owner.Creature, DynamicVars["Thorns"].GetCalculatedValue(), Owner.Creature, this);
        await PowerCmd.Apply<ShieldOfVoicesPower>(choiceContext, Owner.Creature, DynamicVars["Slots"].IntValue, Owner.Creature, this);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CoreKeywords.Potent),
    ];

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(4m);
        DynamicVars["ThornsBase"].UpgradeValueBy(2m);
        DynamicVars["ThornsExtra"].UpgradeValueBy(2m);
        DynamicVars["Slots"].UpgradeValueBy(1m);
    }
}