using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Extensions;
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
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;


public class StormSphere() : SpellCard(4, 3, CardType.Attack, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, CoreKeywords.Lightning];

    public override Dictionary<string, (int step, int mult)> PotencyVars => new()
    {
        { "Damage", (5, 10) }
    };
    protected override IEnumerable<DynamicVar> CardVars => [new DamageVar(20, ValueProp.Unpowered)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars["Damage"].GetCalculatedValue()).FromCard(this, cardPlay).WithValueProp(ValueProp.Move)
            .TargetingAllOpponents(CombatState).Execute(choiceContext);

        for (int i = 0; i < 4; i++)
        {
            
            var card = CombatState.CreateCard(ModelDb.Card<LightningStrike>().ToMutable(), Owner);
            if (i % 2 == 0)
            {
                await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Draw, Owner, CardPilePosition.Top);
            }
            else
            {
                await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Discard, Owner);
            }

            CardCmd.Preview(card, 0.8f);
        }
    }

    protected override void OnUpgrade()
    {
       RemoveKeyword(CardKeyword.Exhaust);
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<LightningStrike>(),
    ];
}