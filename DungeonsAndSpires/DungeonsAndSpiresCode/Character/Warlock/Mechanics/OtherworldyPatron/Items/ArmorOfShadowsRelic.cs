using BaseLib.Utils;
using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using DungeonsAndSpires.DungeonsAndSpiresCode.Relics;
using DungeonsAndSpires.DungeonsAndSpiresCode.SpellSlots;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Character.Mechanics.OtherworldyPatron.Items;

[Pool(typeof(WarlockRelicPool))]
public class ArmorOfShadowsRelic : DungeonsAndSpiresRelic
{
    public override RelicRarity Rarity => RelicRarity.Event;

    private bool _hasPlayed = false;
    
    // the first spell you cast each combat gives Plating equal to its level, unless it generates an exhaustion.
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Player != Owner)
            return;
        if(_hasPlayed)
            return;
        if(cardPlay.Card is not SpellCard spell || spell.Level < 1)
            return;
        if(spell.Level > Owner.Creature.GetPowerAmount<EmpowerPatronPower>())
            return;

        await PowerCmd.Apply<PlatingPower>(choiceContext, Owner.Creature, spell.Level, Owner.Creature, null);
        _hasPlayed = true;
    }

    public override Task BeforeCombatStart()
    {
        _hasPlayed = false;
        return Task.CompletedTask;
    }
}