# Grid movement test

Open **GridMovementTest** from `Assets/Scenes/Features`.

- Use **WASD**, the arrow keys, a controller's **left stick**, or its **D-pad** to move one grid cell at a time.
- Green cells are valid. Red cells are blocked; the player must stay in its current cell when moving toward one.
- Immediately after opening the scene, press **F4**. The Console should say the blocked neighbour was rejected.
- Immediately after opening the scene, press **F5**. The Console should say 20 repeated moves ended at the starting cell with zero positional drift.

The player is snapped to the exact centre of each destination cell after every movement animation. This prevents small floating-point errors from building up over repeated moves.
