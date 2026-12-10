# Player movement test

Open `Assets/Scenes/Features/PlayerMovementTest.unity` and enter Play mode.

- Move with `WASD`, or a connected controller's left stick or D-pad.
- The panel identifies the input device currently moving the player.
- Press `F2` to block/unblock input; the player must stop immediately.
- Press `F3` to pause/resume; the player must not move while paused.
- The stability guard stays `PASS` during repeated movement. It reports an error if it detects invalid velocity or a teleport-sized movement step.

This is a focused test scene. It does not alter the existing gameplay scene.
