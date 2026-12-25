"""First person, shoulders, field of view and photo mode.

    devharness --profile Dev check game-checks/views.py --use bin/Release/BetterCamera.dll

First and third person each keep their own field of view, so what Alt+Scroll says also tells which one is on.
"""

import math
import time

MODS = ["BetterCamera"]

# Flat, open ground in the test world.
SITE = (-283, 283)


def before_each(game):
    """Start at noon on open ground, unnoticed."""
    game.console("tod 0.5")
    game.console("env Clear")
    game.cheat("god", True)
    game.cheat("ghost", True)
    if not game.state()["takesInput"]:
        game.press("Escape")
    game.wait_until(lambda: game.state()["takesInput"], "the windows to close")
    if math.dist(game.state()["position"][::2], SITE) > 50:
        game.console(f"goto {SITE[0]} {SITE[1]}")
        game.wait_until(lambda: arrived(game), "the character to arrive", timeout=60)
        # The ground takes a moment to load around it.
        time.sleep(5)
    game.move([SITE[0], 600, SITE[1]])
    time.sleep(0.5)


def arrived(game):
    """Whether the character is standing still at the site, after the teleport."""
    before = game.state()["position"]
    time.sleep(0.5)
    after = game.state()["position"]
    return math.dist(after[::2], SITE) < 5 and math.dist(before, after) < 0.01 and after[1] > 31


def scroll(game, wheel, expected):
    """Hold Alt and scroll, and wait for the field of view it says."""
    since = game.now()
    with game.controls.held("Alt"):
        time.sleep(0.1)
        game.controls.click(wheel)
        time.sleep(0.1)
    game.wait_for_message(f"Field of view: {expected}", since)


def check_shoulder(game):
    """K moves the camera to the other shoulder and back."""
    for side in ("Left shoulder", "Right shoulder"):
        since = game.now()
        game.press("K")
        game.wait_for_message(side, since)


def check_field_of_view_of_each_person(game):
    """Alt+Scroll changes the view, and L switches to first person and back, which has a field of view of its own."""
    scroll(game, "wheeldown", 70)
    scroll(game, "wheeldown", 75)
    game.press("L")
    time.sleep(1)
    scroll(game, "wheeldown", 70)
    game.press("L")
    time.sleep(1)
    scroll(game, "wheelup", 70)
    scroll(game, "wheelup", 65)


def check_first_person_hides_the_head(game):
    """The head is cut out of the body in first person, so it isn't in the way."""
    game.press("L")
    game.wait_until(lambda: any("First person: cut" in entry["text"] for entry in game.log()), "the head to be cut")
    game.press("L")
    time.sleep(1)


def check_photo_mode_leaves_the_character_standing(game):
    """In photo mode, W flies the camera and the character stays where it is. Out of it, W walks again."""
    before = game.state()["position"]
    since = game.now()
    game.press("J")
    game.wait_for_message("Photo mode on", since)
    game.press("W", seconds=1.5)
    game.expect(math.dist(before, game.state()["position"]) < 0.1, "the character to stand still in photo mode")
    since = game.now()
    game.press("J")
    game.wait_for_message("Photo mode off", since)
    game.press("W", seconds=1.5)
    game.expect(math.dist(before, game.state()["position"]) > 1, "the character to walk after photo mode")
