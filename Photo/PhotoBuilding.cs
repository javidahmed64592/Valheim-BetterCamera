using BepInEx.Configuration;

using BetterCamera.Core;

using UnityEngine;

namespace BetterCamera.Photo;

/// <summary>
/// Building from the photo mode camera with a build tool out: a hammer, hoe, cultivator or another mod's tool, such
/// as PaintBrush's brush. It's the same as flying with the game's debug mode and using them.
/// <list type="bullet">
/// <item>Vanilla stops the character taking input in free fly, which also stops building, so building input is
/// let through while a build tool is out (Player.TakeInput). The character itself still stands still, as its
/// movement and attacks come from PlayerController, which stays off.</item>
/// <item>Reach is measured from the camera instead of the character's eyes, and is Build Reach long.</item>
/// <item>Workbenches and other build stations count as in range when the camera is in their range, not the
/// character.</item>
/// <item>Photo mode's own mouse, scroll, roll, reset and faster keys step aside for the build controls; flying,
/// Alt+scroll speed and the other photo mode keys still work.</item>
/// </list>
/// </summary>
internal static class PhotoBuilding
{
    /// <summary>Without it, photo mode ignores build tools: the camera can't build, as in vanilla free fly.</summary>
    public const string Feature = "Building in photo mode";

    private static ConfigEntry<bool> _allowed;
    private static ConfigEntry<float> _reach;

    /// <summary>
    /// The frame Player.TakeInput was last let through for building. Vanilla reads the hotbar keys in that frame,
    /// so photo mode doesn't read them again (which would undo the swap).
    /// </summary>
    public static int InputFrame { get; private set; } = -1;

    public static void BindConfig(ConfigFile config)
    {
        // Synced, so a server's admins decide whether players can build from the camera, and how far.
        _allowed = config.Bind("Photo Mode", "Allow Building", true,
            new ConfigDescription("Lets players use a hammer or other build tool from the photo mode camera. Server " +
                "admins can turn it off for everyone. (Synced with server)",
                null, new ConfigurationManagerAttributes { IsAdminOnly = true }));
        _reach = config.Bind("Photo Mode", "Build Reach", 16f,
            new ConfigDescription("While using a hammer or other build tool in photo mode, how far from the camera you can " +
                "build, in metres (vanilla reach from your character is 5). (Synced with server)",
                new AcceptableValueRange<float>(2f, 30f), new ConfigurationManagerAttributes { IsAdminOnly = true }));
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
            && _allowed.Value
            && player.InPlaceMode();
    }

    public static bool IsActive()
    {
        return IsActive(Player.m_localPlayer);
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
