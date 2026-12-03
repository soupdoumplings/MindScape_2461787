# A* pathfinding test scene

Open `Assets/Scenes/Features/AStarPathfindingTest.unity` and enter Play mode.

The scene has an 8 by 8 grid. The red cells form a wall with one opening at `(3, 0, 4)`.

- A valid route must go through that opening.
- The scene automatically checks that every route cell is walkable and adjacent.
- It checks that the displayed route cost uses the configured orthogonal cost (10).
- It temporarily closes the opening, confirms that the result is `NoPath`, then restores the opening.

Look in the Console for `[A* Test] PASS`. The test object belongs only to this feature scene, so it does not affect normal gameplay.

The Console also prints `[A* Calculation]` lines. They show the final route, total cost, and each route node's G, H and F costs. This is the simplest way to demonstrate the pathfinding-node and cost calculations during a review.

Current limitation: this version searches across the flat X/Z grid layer. Vertical (Y-axis) navigation is not part of this feature.
