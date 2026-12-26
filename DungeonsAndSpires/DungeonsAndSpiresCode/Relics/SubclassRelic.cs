using DungeonsAndSpires.DungeonsAndSpiresCode.Character;
using DungeonsAndSpires.DungeonsAndSpiresCode.Powers;
using DungeonsAndSpires.DungeonsAndSpiresCode.Relics.Warlock;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Relics;

public abstract class SubclassRelic : DungeonsAndSpiresRelic
{
    //instead of a patch, im just gonna to class-specific combat starts here
    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants,
        ICombatState combatState)    {
        if (!participants.Contains<Creature>(this.Owner.Creature) || Owner.PlayerCombatState.TurnNumber > 1)
            return;

        if (Owner.Character is SorcererCharacter sorcerer)
        {
            
        }
        if (Owner.Character is FighterCharacter fighter)
        {
            await PowerCmd.Apply<FighterSecondWindPower>(choiceContext, Owner.Creature, FighterSecondWindPower.AttacksRequired, Owner.Creature, null);
        }

        if (Owner.Character is RogueCharacter rogue)
        {
            await PowerCmd.Apply<RogueHidePower>(choiceContext, Owner.Creature, 1, Owner.Creature, null);
        }

        if (Owner.Character is WarlockCharacter warlock)
        {
            await PowerCmd.Apply<EmpowerPatronPower>(choiceContext, Owner.Creature, 1, Owner.Creature, null);
        }
    }
}