using BaseLib.Hooks;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Powers;

public class SoundShockPower : DungeonsAndSpiresPower, IOnReverberationTrigger
{
    
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public async Task OnReverberationTriggered(PlayerChoiceContext choiceContext, Creature owner, Creature target)
    {
        if (owner != Owner) return;
        int shock = target.GetPowerAmount<ShockedPower>();
        if (shock == 0) return;
        decimal damage = shock * (Amount/100);
        await CreatureCmd.Damage(choiceContext, target, new DamageVar(damage, ValueProp.Unpowered), Owner);
    }
}