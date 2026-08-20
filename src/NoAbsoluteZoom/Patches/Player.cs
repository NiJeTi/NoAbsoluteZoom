using System.Diagnostics.CodeAnalysis;
using HarmonyLib;
using Rewired;

namespace NoAbsoluteZoom.Patches;

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch(typeof(Player), nameof(Player.GetAxis), typeof(string))]
internal static class Player_GetAxis
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(string actionName, ref float __result)
    {
        if (!actionName.Equals(ZoomManager.AxisName, StringComparison.Ordinal))
        {
            return;
        }

        if (!ZoomManager.TryGetRelative(ZoomManager.CurrentDomain, out var relative))
        {
            return;
        }

        __result = relative;
    }
}
