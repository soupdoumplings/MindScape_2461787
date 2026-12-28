# MIN-27 gate trial

Open Assets/Scenes/Sample/GateTrial.unity in Play Mode. This is a standalone input and interaction test. Matrix validation belongs to MIN-28.

1. Press E at spawn. Nothing should open. Tap W twice to step onto the blue tile. D should be blocked.
2. Press E. Movement should lock. Enter alone should do nothing.
3. Press 1 to choose 7. Expect a hint and a closed gate. Press Escape, then D. The gate should remain closed.
4. Press E, then 1 and 2. The answer 8 should release movement and remove the gate once. D should now cross into cell (2,0,2).
5. Return to the blue tile. E should not repeat the reward. Repeat with D-pad movement, south to start, west or north for choices 1 and 2, and east to cancel.

PuzzleStation accepts a player, cell and correct choice. The caller supplies input and listens for opened, failed, cancelled and solved events. On failure the session stays active. GateTrial changes the exit cell through Grid3D.SetWalkable. The included grid mover uses the main branch neighbour API so it can also respect MIN-26 when reviewed together.
