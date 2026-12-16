# Better Camera: Design

What the mod is meant to be, how its parts fit together, and what was decided on the way. How each part works in detail is in the comments of its class.

## Aim

The right camera for what you're doing: first person to be in the world, further back to see your ship or mount, and a free camera for pictures and for building.

First person should be good enough to play in, not only to look around with: fighting, building and sailing all work.

## How It Works

1. **The zoom** (`Camera/CameraController.cs`): before the game zooms, the limits are set for walking, sailing or riding. Each remembers its own zoom. Zooming in past the minimum goes to first person.
2. **First person** (`FirstPerson/`) uses the game's own body, animations and gear, with the head hidden from the camera but not from its shadow.
3. **Photo mode** (`Photo/`) is the game's free fly camera (the `freefly` command) with our own controls. The character gets no input in free fly, so it stands still while the world goes on.
4. **Building in photo mode** lets building input through while a build tool is out, and measures reach and workbench range from the camera. The building mods work there because they use the same parts of the game.
5. **Melee aim** (`Combat/`) tilts swings with your view, and leans the body into them.

### First Person Facts

These took the most trial and error:

- **The player's animator runs with physics.** A bone changed in `LateUpdate` has to be put back on frames without a physics step, or the changes add up.
- **The game hides a player when the camera is within 2 m**, which also stops the animation. `PlayerFixedUpdatePatch` makes the player visible again.
- **The head isn't hidden by shrinking its bone.** Gear put on while it was shrunk came out huge later. Instead, the head's parts only cast shadows, and skinned meshes get a copy without the head's triangles.
- **In dark places nothing casts a shadow, so Unity stops the animation.** The animator is set to always run in first person.
- **The game's plants disappear close to the camera.** That's a setting on their material, and `NearFoliage` turns it off.

## Saved Data

None, apart from the settings. Every player chooses for themselves, so the mod isn't required (`NotEnforced`). With the mod on a server, `Allow Building` and `Build Reach` come from the server.

## Decisions

- **First person shows your own body.** A second view with only the held items at the bottom of the screen was built and dropped: one way to maintain, and this one looked right.
- **The ship has two views, yours and the ship's centre.** Views from the front, from above and for mounts were built and dropped, as the centre was enough.
- **`Shift+C` changes the ship view**, and leaves `C` for walking.
- **Attacks land on the crosshair in first person**, melee included.
- **Head bob is off by default**, and the view follows only part of looking down, so the body keeps the right size.
- **Photo mode ends when you take damage**, stays within 100 m, and stops at walls.
- **No screenshot key of our own.** `F11` is the game's.
- **Any build tool works in photo mode**, not only hammers. It's the same as flying with `debugmode`, so servers can turn it off.
- **The build reach in photo mode is 16 m**, from the camera.
- **The description stays general:** first person and photo mode are named, the rest isn't a list.

## Good to Know

- Jotunn's buttons don't work in photo mode, because the player takes no input there. Read those keys with `KeyBinding` instead.
- Vector settings show up in the config as long decimals, so each direction has a setting of its own.
