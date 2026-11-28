using BetterCamera.Core;
using BetterCamera.Photo;

using HarmonyLib;

namespace BetterCamera.Patches;

/// <summary>
/// While building in photo mode is turned off (such as by the server), build tools can't be taken out in photo mode.
/// </summary>
[HarmonyPatch(typeof(Humanoid), nameof(Humanoid.EquipItem))]
[Feature(PhotoBuilding.BlockFeature)]
internal static class Humanoid_EquipItem_Patch
{
    private static bool Prefix(Humanoid __instance, ItemDrop.ItemData item, ref bool __result)
    {
        if (PhotoBuilding.BlocksEquip(__instance, item))
        {
            __result = false;
            return false;
        }

        return true;
    }
}
