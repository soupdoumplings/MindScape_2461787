# Pip meets Rook

Choose **Meet Rook** in the main menu or open `Assets/Scenes/Features/WoodlandMeeting.unity` and press Play. Click inside the Game view to give it input focus.

| Action | Keyboard and mouse | Gamepad |
| --- | --- | --- |
| Walk | WASD | Left stick or D-pad |
| Orbit the camera | Hold right mouse and drag | Right stick |
| Talk or read the next line | E or left click | South face button (A on Xbox, Cross on PlayStation) |
| Close a conversation | Escape or walk away | East face button or walk away |

Rook patrols the clearing. Approach him to make him turn toward Pip. Read at your own pace. Advancing past the last line closes the conversation, and you can talk again. Walk into a hedge and then reverse to check collision and control recovery.

## Integration

Pip is a small spaniel kid who collects smooth stones. Rook is the taller fox with a raised brow, a mint bow tie and a brass lapel pin. Their visual prefabs live in `Assets/Art/Woodland`. Each has a forward-facing (+Z) rig with its origin at the feet. The scene supplies the physics bodies and movement components. To reuse a character, parent its prefab to a moving actor at local position zero.

Both rigs measure horizontal travel and blend a small idle breathing motion into a walking cycle. Tune **Stride Length** on **Woodland Gait** or change individual parts and shared materials in Prefab Mode. The animation is procedural and has no root motion.

On Rook's scene instance, **Fox Conversation** exposes the player reference, dialogue lines, interaction distance and patrol distance. Its straight patrol assumes a clear, level stretch between the two endpoints. The demo uses world-relative movement and a single nearby speaker.
