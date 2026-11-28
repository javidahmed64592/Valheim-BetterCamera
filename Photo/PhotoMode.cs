using System.Globalization;

using BepInEx.Configuration;

using BetterCamera.Camera;
using BetterCamera.Core;

using Jotunn.Configs;
using Jotunn.Managers;

using UnityEngine;

namespace BetterCamera.Photo;

/// <summary>
/// A free camera for taking pictures, built on vanilla's free fly camera (the `freefly` console command).
/// <list type="bullet">
/// <item>While it's on, vanilla stops the character taking input, so it stands still, and grass and nearby detail
/// follow the camera. The world keeps going, and taking damage (Character.ApplyDamage) ends photo mode.</item>
/// <item>The camera is flown with this class's own controls instead of vanilla's, so they match the key hints:
/// move, up and down, faster, zoom, speed, roll, look at a point, and follow something that moves.</item>
/// <item>It stays within Max Distance of the character.</item>
/// <item>The map and health are always hidden (PhotoHud); the hide UI key hides the rest, through vanilla's own
/// HUD hiding.</item>
/// <item>The inventory still opens and the hotbar keys still work, so gear can be changed while posing.</item>
/// <item>With a hammer or other build tool out, you can build from the camera (PhotoBuilding).</item>
/// <item>Your character can be hidden for scenery shots (PhotoCharacter), and the camera brought back to it.</item>
/// <item>Screenshots are left to the player (vanilla F11 or their own tool).</item>
/// </list>
/// </summary>
internal static class PhotoMode
{
    /// <summary>
    /// Photo mode's patches: its flight controls, screenshot key, crosshair, inventory, key hints and ending on damage.
    /// Without it, the photo mode key does nothing, and photo mode ends if it was on.
    /// </summary>
    public const string Feature = "Photo mode";

    private const string ButtonName = "BetterCamera_PhotoMode";

    private const float FovStep = 1.1f;
    private const float SpeedStep = 1.2f;
    private const float MinSpeed = 0.25f;
    private const float MaxSpeed = 100f;
    private const float RollSpeed = 45f;
    private const float MaxPitch = 89f;
    private static ConfigEntry<float> _maxDistance;
    private static ConfigEntry<bool> _collisions;
    private static ConfigEntry<float> _startSpeed;
    private static ConfigEntry<float> _fastMultiplier;
    private static ConfigEntry<float> _smoothing;
    private static ConfigEntry<bool> _exitOnDamage;
    private static bool _active;
    private static float _yaw;
    private static float _pitch;
    private static float _roll;
    private static float _fov;
    private static float _speed;
    private static Vector3 _velocity;
    private static Vector3 _acceleration;
    private static Quaternion _rotationVelocity = Quaternion.identity;
    private static bool _damaged;
    private static bool _hudWasHidden;

    /// <summary>
    /// What the camera keeps looking at, with the point on it in its own space.
    /// </summary>
    private static Transform _lookAt;

    private static Vector3 _lookAtPoint;

    /// <summary>
    /// What the camera moves along with, and the camera's offset from it in world axes. The offset doesn't turn
    /// with it: a creature or ship turning would otherwise swing the camera round it.
    /// </summary>
    private static Transform _follow;

    private static Vector3 _followOffset;

    private static string ButtonQueryName => ButtonName + "!" + BetterCameraPlugin.PluginGUID;

    /// <summary>
    /// True while photo mode flies the camera.
    /// </summary>
    public static bool Active
    {
        get
        {
            // Vanilla's freefly command can turn free fly off underneath photo mode. Building switches it off for
            // a moment too, inside Player.TakeInput.
            if (_active && !PhotoBuilding.FreeFlySuspended && (GameCamera.instance == null || !GameCamera.instance.m_freeFly))
            {
                _active = false;
            }

            return _active;
        }
    }

    public static KeyBinding ToggleKey { get; private set; }

    public static KeyBinding RollLeftKey { get; private set; }

    public static KeyBinding RollRightKey { get; private set; }

    public static KeyBinding ResetKey { get; private set; }

    public static KeyBinding HideUiKey { get; private set; }

    public static KeyBinding HideCharacterKey { get; private set; }

    public static KeyBinding ReturnKey { get; private set; }

    public static bool LookingAt => _lookAt != null;

    public static bool Following => _follow != null;

    public static void BindConfig(ConfigFile config)
    {
        ToggleKey = KeyBinding.Bind(config, "Keybinds", "Photo Mode", KeyCode.J, KeyModifier.None,
            "Turns photo mode on and off: a free camera for taking pictures while your character stands still. " +
            "Rebindable from the in-game controls menu.");
        InputManager.Instance.AddButton(BetterCameraPlugin.PluginGUID, new ButtonConfig { Name = ButtonName, Config = ToggleKey.KeyEntry });
        RollLeftKey = KeyBinding.Bind(config, "Keybinds", "Photo Mode Roll Left", KeyCode.Q, KeyModifier.None, "In photo mode, tilts the camera to the left.");
        RollRightKey = KeyBinding.Bind(config, "Keybinds", "Photo Mode Roll Right", KeyCode.E, KeyModifier.None, "In photo mode, tilts the camera to the right.");
        ResetKey = KeyBinding.Bind(config, "Keybinds", "Photo Mode Reset", KeyCode.R, KeyModifier.None, "In photo mode, levels the camera and resets the zoom.");
        HideUiKey = KeyBinding.Bind(config, "Keybinds", "Photo Mode Hide UI", KeyCode.U, KeyModifier.None,
            "In photo mode, hides or shows what's left of the UI (hotbar, key hints, status effects, crosshair " +
            "and messages). The map and health are always hidden in photo mode.");
        HideCharacterKey = KeyBinding.Bind(config, "Keybinds", "Photo Mode Hide Character", KeyCode.H, KeyModifier.None,
            "In photo mode, hides or shows your character, for shots of the scenery.");
        ReturnKey = KeyBinding.Bind(config, "Keybinds", "Photo Mode Return", KeyCode.C, KeyModifier.None,
            "In photo mode, brings the camera back to just behind your character, looking at them.");

        const string section = "Photo Mode";
        _maxDistance = config.Bind(section, "Max Distance", 100f,
            new ConfigDescription("How far the photo mode camera can fly from your character, in metres.",
                new AcceptableValueRange<float>(5f, 1000f)));
        _collisions = config.Bind(section, "Collisions", true,
            "The camera stops at walls, the ground and other solid things, and slides along them, instead of flying " +
            "through them.");
        _startSpeed = config.Bind(section, "Speed", 5f,
            new ConfigDescription("How fast the camera flies in photo mode, in metres per second. Alt + scroll " +
                "changes it while flying, and the new speed is kept for next time.",
                new AcceptableValueRange<float>(MinSpeed, MaxSpeed)));
        _fastMultiplier = config.Bind(section, "Fast Multiplier", 4f,
            new ConfigDescription("How much faster the camera flies while holding the run key.",
                new AcceptableValueRange<float>(1f, 20f)));
        _smoothing = config.Bind(section, "Smoothing", 0f,
            new ConfigDescription("Seconds the camera takes to catch up with your movement and turning, for smooth " +
                "shots. 0 follows your input exactly.",
                new AcceptableValueRange<float>(0f, 2f)));
        _exitOnDamage = config.Bind(section, "Exit On Damage", true,
            "Leaves photo mode when your character takes damage, so you can defend yourself.");
    }

    /// <summary>
    /// The toggle key and leaving on damage, from the plugin's Update.
    /// </summary>
    public static void UpdateInput(Player player)
    {
        if (!SafePatcher.IsOn(Feature))
        {
            Exit(player, null);
            return;
        }

        if (Active && (player.IsDead() || (_exitOnDamage.Value && _damaged)))
        {
            Exit(player, "$bettercamera_photo_damage");
            return;
        }

        if (Active)
        {
            PhotoBuilding.PutAwayBlockedTool(player);
        }

        // The build menu takes the keys while it's open, such as typing in its search box or BetterHammer's H to
        // hide a piece.
        if (CameraController.Blocked() || Hud.IsPieceSelectionVisible())
        {
            return;
        }

        // Jotunn only reports its buttons while the player takes input, which vanilla stops in free fly, so in
        // photo mode the keys are read directly.
        if (Active)
        {
            if (ToggleKey.IsDown())
            {
                Exit(player, "$bettercamera_photo_off");
            }
            else if (HideUiKey.IsDown() && Hud.instance != null)
            {
                Hud.instance.m_userHidden = !Hud.instance.m_userHidden;
            }
            else if (HideCharacterKey.IsDown())
            {
                PhotoCharacter.Toggle();
            }
            else if (ReturnKey.IsDown())
            {
                ReturnToCharacter(player);
            }
            else
            {
                UpdateHotbar(player);
            }
        }
        else if (ZInput.GetButtonDown(ButtonQueryName) && ToggleKey.Accepts())
        {
            Enter(player);
        }
    }

    /// <summary>
    /// The hotbar keys, which vanilla skips in free fly, so a hammer (or anything else) can be taken out in photo
    /// mode. While building, vanilla reads them itself (PhotoBuilding lets its input through), so they're left
    /// to it then, including in the frame the tool is swapped away.
    /// </summary>
    private static void UpdateHotbar(Player player)
    {
        if (PhotoBuilding.IsActive(player) || PhotoBuilding.InputFrame == Time.frameCount)
        {
            return;
        }

        for (int i = 1; i <= 8; i++)
        {
            string button = "Hotbar" + i.ToString(CultureInfo.InvariantCulture);
            if (ZInput.GetButtonDown(button) || ZInput.GetButtonDown(button + "Alt"))
            {
                // So vanilla doesn't use it again this frame, once a build tool is out and it takes input.
                ZInput.ResetButtonStatus(button);
                ZInput.ResetButtonStatus(button + "Alt");
                player.UseHotbarItem(i);
                return;
            }
        }
    }

    private static void Enter(Player player)
    {
        GameCamera camera = GameCamera.instance;
        if (camera == null || camera.m_freeFly || player.IsDead())
        {
            return;
        }

        // Start from wherever the camera is now, looking the same way.
        Vector3 angles = camera.transform.eulerAngles;
        _yaw = angles.y;
        _pitch = Mathf.Clamp(Mathf.DeltaAngle(0f, angles.x), -MaxPitch, MaxPitch);
        _roll = 0f;
        _fov = CameraController.GameplayFov;
        _speed = _startSpeed.Value;
        _velocity = Vector3.zero;
        _acceleration = Vector3.zero;
        _rotationVelocity = Quaternion.identity;
        _lookAt = null;
        _follow = null;
        _damaged = false;
        _hudWasHidden = Hud.instance != null && Hud.instance.m_userHidden;

        camera.m_freeFly = true;
        _active = true;
        player.Message(MessageHud.MessageType.TopLeft, Localization.instance.Localize("$bettercamera_photo_on"));
    }

    /// <summary>
    /// The local player took damage. Health itself isn't watched, as it also falls without any damage, such as when
    /// food wears off and lowers the maximum.
    /// </summary>
    public static void OnDamaged()
    {
        _damaged |= Active;
    }

    /// <summary>
    /// Back to the normal camera, with the HUD shown or hidden as it was before photo mode.
    /// </summary>
    public static void Exit(Player player, string messageToken)
    {
        if (!_active)
        {
            return;
        }

        _active = false;
        _lookAt = null;
        _follow = null;
        GameCamera camera = GameCamera.instance;
        if (camera != null)
        {
            camera.m_freeFly = false;
        }

        PhotoHud.Restore();
        PhotoCharacter.Reset();
        if (Hud.instance != null)
        {
            Hud.instance.m_userHidden = _hudWasHidden;
        }

        if (player != null && messageToken != null)
        {
            player.Message(MessageHud.MessageType.TopLeft, Localization.instance.Localize(messageToken));
        }
    }

    /// <summary>
    /// Opens and closes the inventory in photo mode, so you can change gear while posing. Vanilla skips all its
    /// inventory keys in free fly; this does what it would do otherwise, from the end of InventoryGui.Update, so it
    /// happens at the same point (closing with Escape doesn't also open the menu).
    /// </summary>
    public static void UpdateInventory(InventoryGui gui)
    {
        Player player = Player.m_localPlayer;
        if (!Active || player == null || player.IsDead()
            || (Chat.instance != null && Chat.instance.HasFocus()) || Console.IsVisible() || Menu.IsVisible()
            || Minimap.IsOpen() || TextInput.IsVisible())
        {
            return;
        }

        if (InventoryGui.IsVisible())
        {
            bool close = ZInput.GetButtonDown("Inventory") || ZInput.GetKeyDown(KeyCode.Escape) || ZInput.GetButtonDown("Use");
            if (gui.m_shownFrames > 1 && close)
            {
                ZInput.ResetButtonStatus("Inventory");
                ZInput.ResetButtonStatus("Use");
                gui.Hide();
            }
        }
        else if (gui.m_hiddenFrames > 1 && ZInput.GetButtonDown("Inventory"))
        {
            ZInput.ResetButtonStatus("Inventory");
            gui.Show(null);
        }
    }

    /// <summary>
    /// Flies the camera, in place of vanilla's UpdateFreeFly.
    /// </summary>
    public static void UpdateCamera(GameCamera camera, float dt)
    {
        Transform transform = camera.transform;
        Vector3 move = Vector3.zero;
        float fast = 1f;
        bool building = PhotoBuilding.IsActive();
        if (building)
        {
            // Building aims with the camera, so it stays level and under the mouse.
            _lookAt = null;
            _follow = null;
            _roll = 0f;
        }

        // The build menu needs the mouse, as the inventory does.
        if (!CameraController.Blocked() && !Hud.IsPieceSelectionVisible())
        {
            move = ReadInput(camera, dt, building, out bool running);
            fast = running && !building ? _fastMultiplier.Value : 1f;
        }

        PhotoHud.Hide();
        PhotoCharacter.Apply(Player.m_localPlayer);

        // Forward, back and sideways go where the camera faces (also while it looks at something), without the
        // roll; up and down always go straight up and down.
        Quaternion look = Quaternion.Euler(0f, _yaw, 0f) * Quaternion.Euler(_pitch, 0f, 0f);
        Quaternion facing = transform.rotation * Quaternion.Euler(0f, 0f, -_roll);
        move = Vector3.ClampMagnitude(move, 1f);
        Vector3 target = ((facing * new Vector3(move.x, 0f, move.z)) + (Vector3.up * move.y)) * (_speed * fast);
        _velocity = _smoothing.Value <= 0f
            ? target
            : Vector3.SmoothDamp(_velocity, target, ref _acceleration, _smoothing.Value, Mathf.Infinity, dt);

        // Where the camera starts from this frame: with what it follows, it has moved along with it.
        Vector3 start = transform.position;
        Vector3 position;
        if (_follow != null)
        {
            start = _follow.position + _followOffset;
            position = start + (_velocity * dt);
        }
        else
        {
            // What was followed may have been destroyed, which Unity counts as null: let it go.
            _follow = null;
            position = start + (_velocity * dt);
        }

        position = Collide(camera, start, KeepNearPlayer(position));
        if (_follow != null)
        {
            _followOffset = position - _follow.position;
        }

        transform.position = position;

        Quaternion rotation = look;
        if (_lookAt != null)
        {
            Vector3 towards = _lookAt.TransformPoint(_lookAtPoint) - position;
            if (towards.sqrMagnitude > 0.0001f)
            {
                rotation = Quaternion.LookRotation(towards, Vector3.up);
            }
        }
        else
        {
            // Likewise for a destroyed look-at target.
            _lookAt = null;
        }

        rotation *= Quaternion.Euler(0f, 0f, _roll);
        transform.rotation = _smoothing.Value <= 0f
            ? rotation
            : Utils.SmoothDamp(transform.rotation, rotation, ref _rotationVelocity, _smoothing.Value, 9999f, dt);

        camera.m_camera.fieldOfView = _fov;
        camera.m_skyCamera.fieldOfView = _fov;

        // Vanilla only draws from up close (0.1 m rather than 0.5 m) when something is near, which its free fly
        // doesn't check. Photo mode always does, so it can go right up to walls without seeing into them.
        if (camera.m_camera.nearClipPlane != camera.m_nearClipPlaneMin)
        {
            camera.m_camera.nearClipPlane = camera.m_nearClipPlaneMin;
        }
    }

    /// <summary>
    /// Turning, zoom, speed, roll and the click targets. Returns the movement keys as a direction. While building,
    /// the mouse buttons, plain scroll, roll, reset and run keys are left to the build controls (place, remove,
    /// rotate, and run is vanilla's place-without-snapping key).
    /// </summary>
    private static Vector3 ReadInput(GameCamera camera, float dt, bool building, out bool running)
    {
        Vector2 mouse = ZInput.GetMouseDelta() * PlayerController.m_mouseSens;
        if (PlayerController.m_invertMouse)
        {
            mouse.y *= -1f;
        }

        if (_lookAt == null)
        {
            _yaw += mouse.x;
            _pitch = Mathf.Clamp(_pitch - mouse.y, -MaxPitch, MaxPitch);
        }

        // Scroll zooms; with Alt it changes the speed.
        _readingScroll = true;
        float scroll = ZInput.GetMouseScrollWheel();
        _readingScroll = false;
        if (scroll != 0f)
        {
            float step = scroll > 0f ? 1f : -1f;
            if (AltHeld())
            {
                // Rounded, so the config file holds a tidy number. Saved so photo mode starts at it next time.
                _speed = Mathf.Clamp(Mathf.Round(_speed * Mathf.Pow(SpeedStep, step) * 100f) / 100f, MinSpeed, MaxSpeed);
                _startSpeed.Value = _speed;
                ShowSpeed();
            }
            else if (!building)
            {
                _fov = Mathf.Clamp(_fov / Mathf.Pow(FovStep, step), camera.m_freeFlyMinFov, camera.m_freeFlyMaxFov);
            }
        }

        running = false;
        if (!building)
        {
            ReadPhotoKeys(camera, dt);
            running = ZInput.GetButton("Run");
        }

        Vector3 move = Vector3.zero;
        if (ZInput.GetButton("Forward"))
        {
            move += Vector3.forward;
        }

        if (ZInput.GetButton("Backward"))
        {
            move += Vector3.back;
        }

        if (ZInput.GetButton("Left"))
        {
            move += Vector3.left;
        }

        if (ZInput.GetButton("Right"))
        {
            move += Vector3.right;
        }

        if (ZInput.GetButton("Jump"))
        {
            move += Vector3.up;
        }

        if (ZInput.GetButton("Crouch"))
        {
            move += Vector3.down;
        }

        return move;
    }

    /// <summary>
    /// True while photo mode reads the scroll wheel, so the scroll patch lets it through.
    /// </summary>
    private static bool _readingScroll;

    private static bool AltHeld()
    {
        return ZInput.GetKey(KeyCode.LeftAlt) || ZInput.GetKey(KeyCode.RightAlt);
    }

    /// <summary>
    /// While building, Alt+scroll changes the flying speed, so the piece doesn't also rotate.
    /// </summary>
    internal static bool SpeedScrollActive()
    {
        return !_readingScroll && AltHeld() && PhotoBuilding.IsActive();
    }

    /// <summary>
    /// Roll, reset and the click targets, which aren't used while building.
    /// </summary>
    private static void ReadPhotoKeys(GameCamera camera, float dt)
    {
        if (RollLeftKey.IsHeld())
        {
            _roll += RollSpeed * dt;
        }

        if (RollRightKey.IsHeld())
        {
            _roll -= RollSpeed * dt;
        }

        if (ResetKey.IsDown())
        {
            _roll = 0f;
            _fov = CameraController.GameplayFov;
        }

        if (ZInput.GetButtonDown("Attack"))
        {
            ToggleLookAt(camera.transform);
        }

        if (ZInput.GetButtonDown("SecondaryAttack"))
        {
            ToggleFollow(camera.transform);
        }
    }

    /// <summary>
    /// The new speed in the middle of the screen. A new message replaces the last one straight away, and it shows
    /// with the UI hidden too, as that's when the speed is set up for a shot.
    /// </summary>
    private static void ShowSpeed()
    {
        if (MessageHud.instance == null)
        {
            return;
        }

        string text = Localization.instance.Localize("$bettercamera_photo_speed", _speed.ToString("0.0", CultureInfo.CurrentCulture));
        MessageHud.instance.ShowMessage(MessageHud.MessageType.Center, text, showDespiteHiddenHUD: true, log: false);
    }

    private static int RayMask
    {
        get
        {
            if (field == 0)
            {
                field = LayerMask.GetMask("Default", "static_solid", "terrain", "vehicle", "character", "piece",
                    "character_net", "viewblock");
            }

            return field;
        }
    }

    /// <summary>
    /// Keeps the camera looking at the point under the crosshair, or stops. When it stops, looking carries on from
    /// where the camera points, so it doesn't jump.
    /// </summary>
    private static void ToggleLookAt(Transform camera)
    {
        if (_lookAt != null)
        {
            _lookAt = null;
            Vector3 forward = camera.forward;
            _yaw = Quaternion.LookRotation(forward).eulerAngles.y;
            _pitch = Mathf.Clamp(-Mathf.Asin(Mathf.Clamp(forward.y, -1f, 1f)) * Mathf.Rad2Deg, -MaxPitch, MaxPitch);
            return;
        }

        if (Physics.Raycast(camera.position, camera.forward, out RaycastHit hit, 10000f, RayMask))
        {
            _lookAt = hit.collider.transform;
            _lookAtPoint = _lookAt.InverseTransformPoint(hit.point);
        }
    }

    /// <summary>
    /// Moves the camera along with what's under the crosshair (such as a ship or a creature), or stops. Only its
    /// movement is followed, not its turning.
    /// </summary>
    private static void ToggleFollow(Transform camera)
    {
        if (_follow != null)
        {
            _follow = null;
            return;
        }

        if (Physics.Raycast(camera.position, camera.forward, out RaycastHit hit, 10000f, RayMask))
        {
            // The whole object (a ship, a creature) rather than the part that was hit.
            _follow = hit.collider.attachedRigidbody != null ? hit.collider.attachedRigidbody.transform : hit.collider.transform;
            _followOffset = camera.position - _follow.position;
        }
    }

    /// <summary>
    /// Puts the camera just behind and above your character, looking at their head, for when it's been flown
    /// out of sight of them. Stops looking at or following anything.
    /// </summary>
    private static void ReturnToCharacter(Player player)
    {
        GameCamera camera = GameCamera.instance;
        if (camera == null || player.m_eye == null)
        {
            return;
        }

        Vector3 head = player.m_eye.position;
        Vector3 back = Vector3.ProjectOnPlane(player.transform.forward, Vector3.up).normalized;
        Vector3 position = head - (back * ReturnDistance) + (Vector3.up * ReturnHeight);
        Vector3 towards = head - position;

        _lookAt = null;
        _follow = null;
        _velocity = Vector3.zero;
        _acceleration = Vector3.zero;
        _yaw = Quaternion.LookRotation(towards).eulerAngles.y;
        _pitch = Mathf.Clamp(-Mathf.Atan2(towards.y, new Vector2(towards.x, towards.z).magnitude) * Mathf.Rad2Deg, -MaxPitch, MaxPitch);
        camera.transform.SetPositionAndRotation(position, Quaternion.Euler(_pitch, _yaw, _roll));
    }

    /// <summary>
    /// Where the return key puts the camera: metres behind the character's head, and above it.
    /// </summary>
    private const float ReturnDistance = 3f;

    private const float ReturnHeight = 0.5f;

    /// <summary>Extra space kept between the image and a wall or the ground, in metres.</summary>
    private const float CollisionMargin = 0.05f;

    /// <summary>
    /// How close the camera's centre can get to a wall or the ground: far enough that the corners of what it draws
    /// (its near clip plane, at the current zoom) stay out of it, so you can't see inside.
    /// </summary>
    private static float CollisionRadius(UnityEngine.Camera camera)
    {
        float near = camera.nearClipPlane;
        float halfHeight = near * Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float halfWidth = halfHeight * camera.aspect;
        return Mathf.Sqrt((near * near) + (halfHeight * halfHeight) + (halfWidth * halfWidth)) + CollisionMargin;
    }

    /// <summary>What the camera can't fly through: terrain, rocks, trees, built pieces and ships.</summary>
    private static int SolidMask
    {
        get
        {
            if (field == 0)
            {
                field = LayerMask.GetMask("Default", "static_solid", "terrain", "piece", "vehicle");
            }

            return field;
        }
    }

    /// <summary>
    /// Moves from start towards end, stopping at anything solid and sliding along it. Twice, so it can slide into a
    /// corner and stop there. Creatures, your character and plants don't block it.
    /// </summary>
    private static Vector3 Collide(GameCamera camera, Vector3 start, Vector3 end)
    {
        if (!_collisions.Value || camera.m_camera == null)
        {
            return end;
        }

        float radius = CollisionRadius(camera.m_camera);

        Vector3 position = start;
        Vector3 remaining = end - start;
        for (int i = 0; i < 3 && remaining.sqrMagnitude > 1e-8f; i++)
        {
            float distance = remaining.magnitude;
            Vector3 direction = remaining / distance;
            if (!Physics.SphereCast(position, radius, direction, out RaycastHit hit, distance, SolidMask,
                QueryTriggerInteraction.Ignore))
            {
                return position + remaining;
            }

            // Stop just short of what was hit, then slide the rest of the way along its surface.
            float travel = Mathf.Max(0f, hit.distance - 0.01f);
            position += direction * travel;
            remaining = Vector3.ProjectOnPlane(direction * (distance - travel), hit.normal);
        }

        return position;
    }

    private static Vector3 KeepNearPlayer(Vector3 position)
    {
        Player player = Player.m_localPlayer;
        if (player == null)
        {
            return position;
        }

        Vector3 centre = player.m_eye != null ? player.m_eye.position : player.transform.position;
        Vector3 offset = position - centre;
        float max = _maxDistance.Value;
        return offset.sqrMagnitude > max * max ? centre + (offset.normalized * max) : position;
    }
}
