using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Extensions;
using DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Spells;

public class PrismaticForm() : SpellCard(9, 3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<PrismaticFormPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
        if(Owner.Creature.GetPowerAmount<PrismaticFormPower>() > 1) return;
        var attacks = Owner.PlayerCombatState.AllCards.Where(c => c.Type == CardType.Attack);
        foreach (var card in attacks)
        {
            var types = card.Keywords.GetMissingElements();
            CardKeyword newType = Owner.RunState.Rng.CombatCardGeneration.NextItem(types);
            card.AddKeyword(newType);
        }
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<ShockedPower>(),
        HoverTipFactory.FromPower<Reverberation>(),
        HoverTipFactory.FromPower<FrostbitePower>(),
    ];

    protected override void OnUpgrade()
    {
        AddKeyword(CoreKeywords.Ritual);
    }
}