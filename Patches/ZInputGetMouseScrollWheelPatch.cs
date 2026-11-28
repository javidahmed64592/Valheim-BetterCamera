using BetterCamera.Camera;
using BetterCamera.Core;
using BetterCamera.Photo;

using HarmonyLib;

namespace BetterCamera.Patches;

/// <summary>
/// Alt+scroll changes the field of view, so vanilla's camera zoom (and anything else reading the scroll wheel)
/// doesn't also get it. The field of view handler reads it itself while this lets it through. Likewise, while
/// building in photo mode, Alt+scroll changes the flying speed and doesn't also rotate the piece.
/// </summary>
[HarmonyPatch(typeof(ZInput), nameof(ZInput.GetMouseScrollWheel))]
[Feature(Feature)]
internal static class ZInput_GetMouseScrollWheel_Patch
{
    /// <summary>Without it, Alt+scroll still changes the field of view but also zooms the camera.</summary>
    public const string Feature = "Alt+scroll doesn't zoom";

    [HarmonyPostfix]
    private static void Postfix(ref float __result)
    {
        if (__result != 0f && (CameraController.FovScrollActive(Player.m_localPlayer) || PhotoMode.SpeedScrollActive()))
        {
            __result = 0f;
        }
    }
}
