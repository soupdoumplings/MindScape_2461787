# Obstacle pathfinding test

Open `Assets/Scenes/Features/ObstaclePathfindingTest.unity` and enter Play mode.

The scene uses the free Unity Starter Assets environment box and wall prefabs already included in this project. Every visible obstacle sits on a grid cell marked blocked, so the scene model and A* data use the same layout.

The representative 10 by 10 grid checks:

- A route exists from `(0, 0, 0)` to `(9, 0, 9)` through the obstacle-course openings.
- Every returned route node is walkable; none is under a Starter Assets obstacle.
- The opening at `(3, 0, 4)` is temporarily closed. This creates a complete wall and must return `NoPath`.
- The opening is restored and the normal displayed route is recalculated.

Look for `[Obstacle Test] SUMMARY PASS` in the Unity Console. The cyan line and yellow nodes come from the calculated A* route. This scene is for testing only and does not change the gameplay scene.
