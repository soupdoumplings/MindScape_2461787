# NPC navigation

Open **NPC Navigation Test** from the menu. The courier starts at (0,0,0).

- Press **1** to watch it pass through the gap at (3,0,4) and reach (7,0,7).
- Press **2** to request a wall cell. Expect InvalidEndpoint and a stationary courier.
- Press **3** to close the gap. Expect NoPath and a stationary courier.

Each key resets the demonstration. The navigator uses the project's A* planner and moves between cell centres. This scene uses a stationary, axis-aligned, single-layer grid with cardinal movement. Changes that block a remaining node cancel travel. Request another path to resume. This demo uses a sphere NPC and keyboard controls.
