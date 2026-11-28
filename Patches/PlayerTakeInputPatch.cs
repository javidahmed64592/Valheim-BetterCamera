using BetterCamera.Core;
using BetterCamera.Photo;

using HarmonyLib;

namespace BetterCamera.Patches;

/// <summary>
/// Lets building input through in photo mode while holding a build tool, which vanilla's free fly stops.
/// </summary>
[HarmonyPatch(typeof(Player), "TakeInput")]
[Feature(PhotoBuilding.Feature)]
internal static class Player_TakeInput_Patch
{
    [HarmonyPrefix]
    private static void Prefix(Player __instance, out bool __state)
    {
        __state = PhotoBuilding.BeforeTakeInput(__instance);
    }

    /// <summary>
    /// A finalizer, so free fly is switched back on even if something in the call throws.
    /// </summary>
    [HarmonyFinalizer]
    private static void Finalizer(bool __state)
    {
        PhotoBuilding.AfterTakeInput(__state);
    }
}
