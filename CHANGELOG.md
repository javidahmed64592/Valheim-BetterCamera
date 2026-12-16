# Changelog

## Unreleased

- The mod's safety net for game updates takes less time each frame. Nothing changes in play.

## 0.8.0

- **Settings apply live:** saving the config file applies the changes straight away, in game or on a server, without a restart, including `Left Shoulder`. On a server, synced settings reach every player. The log lists the settings that changed.

## 0.7.1

- Photo mode key hint labels are sized to fit the widest one, so long labels in other languages or fonts are no longer cut off.

## 0.7.0

- **Build in photo mode:** take out a hammer, hoe, cultivator or PaintBrush's brush to build, shape the ground, plant or paint from the free camera while your character stands still. Reach is measured from the camera (`Build Reach`, 16 m), and workbenches and nearby chests (with BetterHammer) need the camera in range. The mouse, scroll and run keys go to the tool, and `Alt+Scroll` still sets the flying speed. Server admins can turn it off with the synced `Allow Building` setting, which also keeps build tools out of hand in photo mode.
- **Solid camera:** the photo mode camera stops at walls, the ground and other solid things and slides along them, without seeing inside (`Collisions`, on by default).
- `Space` and `Ctrl` move the photo mode camera straight up and down, whichever way it faces.
- The hotbar stays visible in photo mode, and its number keys work.
- The flying speed you set with `Alt+Scroll` is kept for next time, also after restarting the game.
- New parts that can turn off on their own after a game update: "Building in photo mode" and "No build tools when building is off".

## 0.6.0

- **Chat in first person:** what you say shows at the top centre of the screen, a little bigger and in bold, instead of jumping between the left and right edges. It sits just below where a raid name or boss health bar shows, so it stays put when they appear.
- **Key combos:** every keybind is now a key plus an optional `Modifier` (`None`, `Shift`, `Ctrl` or `Alt`), both picked from a list in the config, so combos like Shift + B can be bound. Settings from older versions carry over.
- With `debugmode` on, the mod's key combos no longer also trigger the game's debug keys, such as Ctrl+Z toggling flying.
- **Safer after game updates:** if an update breaks part of the mod (such as photo mode, the ship view or aiming with your view), only that part turns off and the log says which, in one line; first person and the field of view still work. If the camera itself breaks, the whole mod turns off cleanly instead of throwing errors.
- **Debug setting:** the new `DisabledFeatures` setting under `[Debug]` turns parts of the mod off by name, for testing.
- Updated Jotunn to 2.30.3.

## 0.5.4

- The first-person camera sits higher, nearer eye level, (`Camera Height` 0.3, up from 0.1; `Camera Forward` 0.08, from 0.12), so your character no longer feels short.
- Settings that were a position or offset (`Camera Offset`, `Bow Aim Offset`, the ship HUD's `Fixed Position`) are now one number per direction, which are easier to edit. If you changed any of them, set them again under their new names.
- In first person, looking down no longer drops the camera to your shoulders, so your body and arms look the right size and you can't see into your shoulders when you look at them (`Head Nod`, 0.25; 1 is the old behaviour).
- In first person, melee swings now go through the crosshair; before, they landed a little below it.
- Fixed your character's animations freezing in first person inside crypts and other dark places.

## 0.5.3

- In first person, your shadow now has its head (and helmet, hair and beard).
- Fixed putting on a helmet in first person: it no longer shows up when you swing, and isn't huge (and breaks the lighting) when you go back to third person.

## 0.5.2

- Melee swings now tilt up or down with your view, in first and third person, so you can hit enemies above or below you on a hill (`Melee Aim Angle`, 45°; 0 is vanilla). Your upper body leans into the swing to match (`Lean Into Swings`).

## 0.5.1

- In first person, berry bushes and other plants no longer vanish when you walk right up to them.

## 0.5.0

- In photo mode, press `H` to hide your character for shots of the scenery, and `C` to bring the camera back to just behind them.

## 0.4.0

- Press `L` to switch between first and third person without zooming all the way in or out.
- Change the field of view with `Alt+Scroll`, separately for first and third person (`Field of View`, vanilla 65°).
- The first-person camera is now steady while moving and attacking. Raise `Head Bob` to have it bob and sway with your head as before.
- The shoulder the camera is over is remembered between games.

## 0.3.0

- Photo mode: press `J` for a free camera to take pictures while your character stands still.
  - Fly, zoom, roll, and look at or follow what's under the crosshair, with key hints for each control.
  - The hotbar, map and health are hidden, and `U` hides the rest of the UI.
  - Open the inventory to change gear while posing.
  - The camera stays within 100 m of your character, and photo mode ends if you take damage.

## 0.2.0

- First person is now made for playing:
  - Your body stays visible apart from the head, so you see your arms and gear with the game's own animations, and the camera moves with your head.
  - Ranged attacks fly to the crosshair, and drawing a bow shifts the view so the bow doesn't cover it.
  - Your body turns to follow your view past 60° (`Body Turn Angle`) and always faces where you look while moving.
  - Head-worn lights shine at the crosshair, and looking down stops at 65° (`Max Look Down`).
- While seated in first person (at the helm, on a chair or riding), you can look over your shoulders and down at your legs, and turning while looking down lifts the view so it stays out of your body (`Seated Turn Angle`, `Seated Max Look Down`, `Seated Max Look Down Sideways`).
- Press `K` to switch the third-person camera between your right and left shoulder.
- The ship view key is now `Shift+C`, so `C` toggles walking as in vanilla.

## 0.1.0

- First release.
- Zoom out further: up to 16 m while walking, 40 m while steering a ship and 24 m while riding (vanilla 8 m, 16 m on ships). Each has its own limits in the config and remembers its own zoom.
- Zoom in past the closest distance for a first-person view, with your body hidden so it doesn't block the view. It stays on when you take the helm, mount up or switch views, until you zoom out.
- In first person, the ship's sail and rudder indicator sits at a fixed spot in front of you instead of beside the helm.
- While steering a ship, press `C` to switch the camera between following you and following the centre of the ship. While steering, `C` no longer toggles walking.
