using System.Reflection.Emit;
using BaseLib.Abstracts;
using BaseLib.Patches.UI;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Patches;

[HarmonyPatch(typeof(OrbModel), nameof(OrbModel.HoverTips), MethodType.Getter)]
static class OrbModelHoverTip
{
    [HarmonyTranspiler]
    private static List<CodeInstruction> CheckForCustomEnergyIconPool(IEnumerable<CodeInstruction> instructions)
    {
        CodeMatcher matcher = new(instructions);
        matcher.MatchStartForward(new CodeMatch(OpCodes.Ldstr, "Evoke"))
            .ThrowIfInvalid("Couldn't find where OrbModel gets its 'Evoke' variable to update energyPrefix.")
            .Advance(-1); // go back to one to ldloc.1 (smartDescription LocString)
        matcher.Insert(
            CodeInstruction.LoadLocal(1), // LocString
            CodeInstruction.LoadArgument(0), // OrbModel
            CodeInstruction.Call(typeof(OrbModelHoverTip), nameof(ReplaceEnergyPrefixValue))
        );
        return matcher.Instructions();
    }
    // Will simply replace the value from the earlier 'energyPrefix' with the EnergyColorName that includes the Delimiter
    private static void ReplaceEnergyPrefixValue(LocString smartDescription, OrbModel instance)
    {
        if (instance.Owner.Character.CardPool is not ICustomEnergyIconPool) return;
        smartDescription.Add("energyPrefix", instance.Owner.Character.CardPool.EnergyColorName);
    }
}

