using System.Diagnostics.CodeAnalysis;
using HarmonyLib;

namespace NoAbsoluteZoom.Patches;

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch(typeof(CameraCockpitState), nameof(CameraCockpitState.UpdateState))]
internal static class CameraCockpitState_UpdateState
{
    private static readonly AccessTools.FieldRef<CameraCockpitState, float> FovAdjustmentRef =
        AccessTools.FieldRefAccess<CameraCockpitState, float>("FOVAdjustment");

    private static readonly AccessTools.FieldRef<CameraCockpitState, float> MinFovRef =
        AccessTools.FieldRefAccess<CameraCockpitState, float>("minFOV");

    private static readonly AccessTools.FieldRef<CameraCockpitState, float> MaxFovRef =
        AccessTools.FieldRefAccess<CameraCockpitState, float>("maxFOV");

    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(CameraCockpitState __instance, CameraStateManager cam)
    {
        var minFov = MinFovRef(__instance);
        var maxFov = MaxFovRef(__instance);

        if (!ZoomManager.TryGetCockpitFov(minFov, maxFov, out var fov))
        {
            return;
        }

        FovAdjustmentRef(__instance) = fov - cam.desiredFOV;
    }
}