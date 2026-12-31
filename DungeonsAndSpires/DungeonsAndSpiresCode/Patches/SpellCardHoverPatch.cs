using DungeonsAndSpires.DungeonsAndSpiresCode.Cards.Core;
using DungeonsAndSpires.DungeonsAndSpiresCode.Nodes;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Patches;

[HarmonyPatch(typeof(NCardHolder), "OnFocus")]
internal static class SpellCardHoverFocusPatch
{
    [HarmonyPostfix]
    private static void Postfix(NCardHolder __instance)
    {
        if (__instance.CardModel is SpellCard spell)
        {
            DASSpellslotUI.SetHoveredSpellLevel(spell.Level);
        }
    }
}

[HarmonyPatch(typeof(NCardHolder), "OnUnfocus")]
internal static class SpellCardHoverUnfocusPatch
{
    [HarmonyPostfix]
    private static void Postfix(NCardHolder __instance)
    {
        DASSpellslotUI.SetHoveredSpellLevel(null);
    }
}
