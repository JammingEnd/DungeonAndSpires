using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Concentration.Orbs;

public class SanctuaryOrb : SpellOrbModel
{
    public override Color DarkenedColor { get; }

    private bool _appliedThisTurn = false;
    
    public override async Task BeforeTurnEndOrbTrigger(PlayerChoiceContext choiceContext) => await Passive(choiceContext, null);

    public override async Task Passive(PlayerChoiceContext choiceContext, Creature? target)
    {
        await CreatureCmd.GainBlock(Owner.Creature, 10, ValueProp.Unpowered, null);
    }

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        //TODO: better clause
        if(target != Owner.Creature || dealer == target || dealer == Owner.Creature)
            return;
        if(_appliedThisTurn)
            return;
        await PowerCmd.Apply<SanctuaryStrengthPower>(choiceContext, dealer, 5, Owner.Creature, _assignedCard);
        _appliedThisTurn = true;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        _appliedThisTurn = false;
    }
}