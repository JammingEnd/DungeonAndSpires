using DungeonsAndSpires.DungeonsAndSpiresCode.AbilityPotency;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Extensions;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;

// deal damage twice, remove all frostbite
public class HeatMetal() : SpellCard(2, 2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CoreKeywords.Fire];
    public override Dictionary<string, (int step, int mult)> PotencyVars => new() { { "energy", (1, 1) } };
        

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new IntVar("PotencyStep", PotencyVars.Values.First().step),
        ..MakeCalculatedVar("energy", 2, (model, creature) => model.Owner.PlayerCombatState.GetPotency()),
        new DamageVar(5, ValueProp.Unpowered)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.IntValue).WithHitCount(2).FromCard(this, cardPlay).Targeting(cardPlay.Target).Execute(choiceContext);
        
        int frostbite = cardPlay.Target.GetPowerAmount<FrostbitePower>();
        if (frostbite > 0)
        {
            int max = (int)Math.Min(DynamicVars["energy"].GetCalculatedValue(), frostbite);
            await PlayerCmd.GainEnergy(max, Owner);
            await PowerCmd.Remove<FrostbitePower>(cardPlay.Target);
        }
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<FrostbitePower>(),
    ];

    protected override void OnUpgrade()
    {
        DynamicVars["energyBase"].UpgradeValueBy(1);
    }
}
