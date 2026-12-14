[![CI](https://img.shields.io/github/actions/workflow/status/javidahmed64592/valheim-bettercamera/ci.yml?branch=main&style=flat-square&label=CI&logo=github)](https://github.com/javidahmed64592/valheim-bettercamera/actions/workflows/ci.yml)
[![Package](https://img.shields.io/github/actions/workflow/status/javidahmed64592/valheim-bettercamera/package.yml?branch=main&style=flat-square&label=Package&logo=github)](https://github.com/javidahmed64592/valheim-bettercamera/actions/workflows/package.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

# BetterCamera

Play Valheim in first person, take pictures in photo mode, and get more control over the camera while walking, sailing and riding.

- **First person**: Zoom all the way in, or press `L`, to play through your character's eyes.
- **Photo mode**: Press `J` for a free camera to take pictures, or take out a hammer or hoe to build from it, while your character stands still.
- **Ship view**: While steering a ship, press `Shift+C` to switch the camera to follow the ship's centre.
- **Field of view**: `Alt+Scroll` widens or narrows the view, with separate settings for first and third person.
- **Switch shoulders**: Press `K` to move the third-person camera between your right and left shoulder. Your choice is remembered.
- **Melee on slopes**: Melee swings tilt up or down with your view, so you can hit enemies above or below you on a hill, in first and third person.
- **Zoom further**: Zoom out up to 16 m while walking, 40 m while steering a ship and 24 m while riding (vanilla 8 m, 16 m on ships). Each has its own limits in the config and remembers its own zoom.

## First Person

Zoom in past the closest third-person distance to switch to first person, and zoom out to leave it. Or press `L` to switch between first and third person, which comes back at the zoom you last had.

- Your body stays visible apart from the head, so you see your arms and gear with the game's own animations. Your shadow keeps its head.
- Raise `Head Bob` if you'd like the camera to bob and sway with your head.
- Bows, spears, staffs and other ranged attacks fly to the crosshair.
- Your body turns with your view once you look more than 60° to the side, and always faces where you look while moving.
- While drawing a bow, the view shifts slightly so the bow doesn't cover the crosshair.
- While sailing, the ship's sail and rudder indicator sits at a fixed spot in front of you.
- What you say in chat shows at the top centre of the screen, slightly bigger and in bold, instead of jumping between the screen edges.

![Walking First Person](https://github.com/javidahmed64592/Valheim-BetterCamera/raw/main/images/walking_first_person.png)

![Sailing First Person](https://github.com/javidahmed64592/Valheim-BetterCamera/raw/main/images/sailing_first_person.png)

## Field of View

Hold `Alt` and scroll to widen or narrow the view, 5° at a time from 30° to 120° (vanilla 65°).
First and third person each keep their own setting, and both are saved in the config under `Field of View`.

![Field of View 60](https://github.com/javidahmed64592/Valheim-BetterCamera/raw/main/images/fov_60.png)

![Field of View 90](https://github.com/javidahmed64592/Valheim-BetterCamera/raw/main/images/fov_90.png)

## Photo Mode

Press `J` to fly a free camera around your character (up to 100 m away) and line up a shot. It stops at walls and the ground rather than flying through them.

| Key            | Action                                                     |
| -------------- | ---------------------------------------------------------- |
| `W A S D`      | Move.                                                      |
| `Space` / `Ctrl` | Move straight up / down.                                 |
| `Shift`        | Move faster.                                               |
| `Scroll`       | Zoom.                                                      |
| `Alt+Scroll`   | Change the speed, which is kept for next time.             |
| `Q` / `E`      | Roll the camera.                                           |
| `R`            | Reset the roll and zoom.                                   |
| `Left-Click`   | Keep looking at what's under the crosshair.                |
| `Middle-Click` | Move along with what's under the crosshair, such as a ship or a creature. |
| `1`–`8`        | Use a hotbar item, such as taking out a hammer to build.   |
| `Tab`          | Open the inventory to change your gear.                    |
| `U`            | Hide or show the rest of the UI.                           |
| `H`            | Hide or show your character, for shots of the scenery.     |
| `C`            | Bring the camera back to just behind your character.       |
| `F11`          | Take a screenshot (vanilla, saved in Valheim's `screenshots` folder). |
| `J`            | Leave photo mode.                                          |

![Photo Mode](https://github.com/javidahmed64592/Valheim-BetterCamera/raw/main/images/photo_mode.png)

### Building in Photo Mode

Take out a hammer, hoe, cultivator or [PaintBrush](https://thunderstore.io/c/valheim/p/Aestelwen/PaintBrush/)'s brush in photo mode to use it from the camera, while your character stands still. It's the same as flying with the game's debug mode and building.

- The mouse, scroll and run keys build as usual (place, remove, build menu, rotate, place without snapping), and the build key hints show.
- You can still fly and use `Alt+Scroll` to change the speed. Roll, zoom, look at and follow are off while the tool is out.
- `R` puts the tool away as usual, which takes you back to taking pictures.
- While the build menu is open, its keys come first: photo mode's keys pause, so you can type in its search box.
- Your reach is measured from the camera, 16 m by default (`Build Reach`, vanilla 5 m from your character).
- Workbenches and other build stations need the camera in their range, not your character.
- Server admins can turn it off for everyone with `Allow Building`, which also stops build tools being taken out in photo mode, or change `Build Reach`. Both are synced, so they apply when the server has the mod installed.
- Works with BetterHammer, BetterHoe and PaintBrush, including their equip keys (`B`, `N` and `O`) and features.

## Ship View

While steering a ship, press `Shift+C` to switch the camera between following you and following the centre of the ship, so you can look all around it.

![Sailing Zoomed Out](https://github.com/javidahmed64592/Valheim-BetterCamera/raw/main/images/sailing_zoomed_out.png)

## Configuration

Settings are in the BepInEx config file `javidahmed64592.bettercamera.cfg`.
Settings marked "(Synced with server)" use the server's values when the server has the mod installed.
Changes saved to the file apply straight away, in game or on a server; a server sends its synced settings to every player.
Each keybind has a key and a `Modifier` (`None`, `Shift`, `Ctrl` or `Alt`), both picked from a list, so combos like Shift + B can be bound.
`DisabledFeatures` under `[Debug]` is for testing: it turns parts of the mod off by name. Leave it empty to play normally.

## Compatibility

- Mods that also change the camera's zoom or position (such as first-person mods) may clash with this one.
- If a game update breaks part of the mod, that part turns off on its own and the log says which one; the rest keeps working.
- This mod has not been tested with a gamepad, only with keyboard and mouse.

## Uninstalling

Nothing is saved to your world or character, so the mod can be removed at any time.

## License

This project is licensed under the MIT License - see the [LICENSE](https://github.com/javidahmed64592/Valheim-BetterCamera/blob/main/LICENSE) file for details.
