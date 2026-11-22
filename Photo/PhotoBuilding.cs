using System;

using BepInEx.Configuration;

using BetterCamera.Core;

using UnityEngine;

namespace BetterCamera.Photo;

/// <summary>
/// Building from the photo mode camera while holding a hammer.
/// <list type="bullet">
/// <item>Vanilla stops the character taking input in free fly, which also stops building, so building input is
/// let through while a hammer is out (Player.TakeInput). The character itself still stands still, as its
/// movement and attacks come from PlayerController, which stays off.</item>
/// <item>Reach is measured from the camera instead of the character's eyes, and is Build Reach long.</item>
/// <item>Workbenches and other build stations count as in range when the camera is in their range, not the
/// character.</item>
/// <item>Photo mode's own mouse, scroll, roll, reset and faster keys step aside for the build controls; flying,
/// Alt+scroll speed and the other photo mode keys still work.</item>
/// </list>
/// Only hammers count, as the hoe and cultivator have their own uses for these keys. Any build tool whose item,
/// prefab or piece table name mentions "hammer" is one, which covers vanilla, BetterHammer's virtual hammer and
/// modded hammers.
/// </summary>
internal static class PhotoBuilding
{
    /// <summary>Without it, photo mode ignores the hammer: the camera can't build, as in vanilla free fly.</summary>
    public const string Feature = "Building in photo mode";

    private static ConfigEntry<float> _reach;

    /// <summary>
    /// The frame Player.TakeInput was last let through for building. Vanilla reads the hotbar keys in that frame,
    /// so photo mode doesn't read them again (which would undo the swap).
    /// </summary>
    public static int InputFrame { get; private set; } = -1;

    public static void BindConfig(ConfigFile config)
    {
        _reach = config.Bind("Photo Mode", "Build Reach", 8f,
            new ConfigDescription("While holding a hammer in photo mode, how far from the camera you can build, " +
                "in metres (vanilla reach from your character is 5).",
                new AcceptableValueRange<float>(2f, 30f)));
    }

    /// <summary>
    /// True while the local player builds from the photo mode camera.
    /// </summary>
    public static bool IsActive(Player player)
    {
        return player != null
            && player == Player.m_localPlayer
            && PhotoMode.Active
            && SafePatcher.IsOn(Feature)
            && player.InPlaceMode()
            && IsHammer(player.GetRightItem());
    }

    public static bool IsActive()
    {
        return IsActive(Player.m_localPlayer);
    }

    private static bool IsHammer(ItemDrop.ItemData item)
    {
        PieceTable table = item?.m_shared?.m_buildPieces;
        return table != null && (ContainsHammer(item.m_shared.m_name)
            || ContainsHammer(item.m_dropPrefab != null ? item.m_dropPrefab.name : null)
            || ContainsHammer(table.name));
    }

    private static bool ContainsHammer(string name)
    {
        return name != null && name.IndexOf("hammer", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    /// <summary>
    /// Called before Player.TakeInput: while building, the free fly check is skipped by switching free fly off for
    /// the call, so every other vanilla reason not to take input (menus, chat, death) still applies.
    /// </summary>
    public static bool BeforeTakeInput(Player player)
    {
        if (!IsActive(player))
        {
            return false;
        }

        FreeFlySuspended = true;
        GameCamera.instance.m_freeFly = false;
        InputFrame = Time.frameCount;
        return true;
    }

    public static void AfterTakeInput(bool switchedOff)
    {
        if (!switchedOff)
        {
            return;
        }

        FreeFlySuspended = false;
        if (GameCamera.instance != null)
        {
            GameCamera.instance.m_freeFly = true;
        }
    }

    /// <summary>
    /// True inside Player.TakeInput while free fly is switched off for building, so photo mode doesn't take it as
    /// having ended.
    /// </summary>
    public static bool FreeFlySuspended { get; private set; }

    /// <summary>
    /// Where build reach is measured from: the camera while building in photo mode, otherwise the eyes as in vanilla.
    /// </summary>
    public static Vector3 ReachOrigin(Player player)
    {
        return IsActive(player) ? GameCamera.instance.transform.position : player.m_eye.position;
    }

    public static float Reach(Player player)
    {
        return IsActive(player) ? _reach.Value : player.m_maxPlaceDistance;
    }

    /// <summary>
    /// Vanilla checks build stations at the character's position. While building in photo mode, the camera's
    /// position is used instead.
    /// </summary>
    public static void StationPoint(ref Vector3 point)
    {
        Player player = Player.m_localPlayer;
        if (player != null && point == player.transform.position && IsActive(player))
        {
            point = GameCamera.instance.transform.position;
        }
    }
}
