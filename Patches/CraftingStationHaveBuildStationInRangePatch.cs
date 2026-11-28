using BetterCamera.Core;
using BetterCamera.Photo;

using HarmonyLib;

using UnityEngine;

namespace BetterCamera.Patches;

/// <summary>
/// While building in photo mode, build stations need the camera in their range rather than the character. This
/// covers placing, removing and the build menu's list of what can be built, which all check the character's
/// position.
/// </summary>
[HarmonyPatch(typeof(CraftingStation), nameof(CraftingStation.HaveBuildStationInRange))]
[Feature(PhotoBuilding.Feature)]
internal static class CraftingStation_HaveBuildStationInRange_Patch
{
    [HarmonyPrefix]
    private static void Prefix(ref Vector3 point)
    {
        PhotoBuilding.StationPoint(ref point);
    }
}
