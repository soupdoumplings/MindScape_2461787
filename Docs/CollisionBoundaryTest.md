# Collision and boundary test

Open **CollisionBoundaryTest** from `Assets/Scenes/Features`, or select it from the main menu.

- Move with **WASD**, controller left stick, or D-pad.
- The blue outer walls are the level boundary. The red blocks are solid obstacles.
- Walk into a wall and an obstacle: the player should stop or slide along it, never pass through it.
- Press **F4** to log the setup check in the Console. It confirms that player controls, the Rigidbody, the player collider, and all six solid scene colliders are active.

The status panel flags a failure if the player ever leaves the permitted play area.
