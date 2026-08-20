using System.Diagnostics.CodeAnalysis;
using HarmonyLib;
using UnityEngine;

namespace NoAbsoluteZoom.Patches;

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch(typeof(DynamicMap), "MapControls")]
internal static class DynamicMap_MapControls
{
    private const float Epsilon = 0.001f;
    private const float RelativeEpsilon = 0.01f;

    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(DynamicMap __instance)
    {
        if (!ZoomManager.TryGetMapZoom(out var target))
        {
            return;
        }

        var current = __instance.mapScaleCenter.localScale.x;

        if (Mathf.Abs(target - current) < Mathf.Max(Epsilon, current * RelativeEpsilon))
        {
            return;
        }

        __instance.SetZoomLevel(target);
    }
}