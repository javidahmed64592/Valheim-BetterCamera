using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

using BetterCamera.Core;
using BetterCamera.Photo;

using HarmonyLib;

using UnityEngine;

namespace BetterCamera.Patches;

/// <summary>
/// Vanilla measures build reach (m_maxPlaceDistance) from the character's eyes, in aiming a piece, removing,
/// copying and choosing the piece to repair. While building in photo mode, it's measured from the camera and is
/// Build Reach long (PhotoBuilding.ReachOrigin and Reach).
/// </summary>
[HarmonyPatch]
[Feature(PhotoBuilding.Feature)]
internal static class Player_BuildReach_Patch
{
    private static readonly FieldInfo EyeField = AccessTools.Field(typeof(Character), nameof(Character.m_eye));
    private static readonly FieldInfo ReachField = AccessTools.Field(typeof(Player), nameof(Player.m_maxPlaceDistance));
    private static readonly MethodInfo PositionGetter = AccessTools.PropertyGetter(typeof(Transform), nameof(Transform.position));
    private static readonly MethodInfo OriginMethod = AccessTools.Method(typeof(PhotoBuilding), nameof(PhotoBuilding.ReachOrigin));
    private static readonly MethodInfo ReachMethod = AccessTools.Method(typeof(PhotoBuilding), nameof(PhotoBuilding.Reach));

    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(Player), "PieceRayTest");
        yield return AccessTools.Method(typeof(Player), "RemovePiece");
        yield return AccessTools.Method(typeof(Player), "CopyPiece");
        yield return AccessTools.Method(typeof(Player), "UpdateWearNTearHover");
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        List<CodeInstruction> codes = [.. instructions];
        int origins = 0;
        int reaches = 0;
        for (int i = 0; i < codes.Count; i++)
        {
            // this.m_eye.position -> PhotoBuilding.ReachOrigin(this)
            if (codes[i].LoadsField(EyeField) && i + 1 < codes.Count && codes[i + 1].Calls(PositionGetter))
            {
                codes[i] = new CodeInstruction(OpCodes.Call, OriginMethod).MoveLabelsFrom(codes[i]);
                codes.RemoveAt(i + 1);
                origins++;
            }

            // this.m_maxPlaceDistance -> PhotoBuilding.Reach(this)
            else if (codes[i].LoadsField(ReachField))
            {
                codes[i] = new CodeInstruction(OpCodes.Call, ReachMethod).MoveLabelsFrom(codes[i]);
                reaches++;
            }
        }

        // Without them, building from the camera would reach from the character instead, so the feature turns off.
        return origins == 0 || reaches == 0
            ? throw new System.InvalidOperationException($"Player.{original.Name} no longer measures build reach from the eyes.")
            : codes.AsEnumerable();
    }
}
