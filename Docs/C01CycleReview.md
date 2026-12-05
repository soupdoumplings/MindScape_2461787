# C01 review and evidence checkpoint

Review date: 2026-12-05  
Cycle: C01 — Project foundation and Unity architecture

## Scope review

The cycle established the runtime foundation, grid walkability/debug tooling, settings work and the first A* pathfinding prototypes. The pathfinding work is deliberately isolated in feature scenes so it can be validated without changing the gameplay scene.

## Delivery status and evidence

| Area | Status | Evidence |
| --- | --- | --- |
| Grid walkability and blocked cells | Merged to `main` | `release: integrate MIN-13 and MIN-14` (`df5a5e8`) |
| Grid debug view | Merged to `main` | `release: integrate MIN-13 and MIN-14` (`df5a5e8`) |
| Settings menu sliders | Integrated in `develop`; not yet in `main` | `merge: fix settings menu sliders` (`1dda7be`) |
| A* node, cost and no-path behaviour | Ready on `feature/a-star-pathfinding`; not yet merged | `Assets/Scenes/Features/AStarPathfindingTest.unity`; Console evidence: `[A* Test] PASS` |
| Calculated path display | Ready on `feature/path-debug-display`; not yet merged | `Assets/Scenes/Features/PathDebugDisplayTest.unity`; cyan route, yellow returned-node markers and refresh count |
| Obstacle-course test | Ready on `feature/obstacle-pathfinding-test`; not yet merged | `Assets/Scenes/Features/ObstaclePathfindingTest.unity`; `[Obstacle Test] SUMMARY PASS` |

## Validation still required

Before marking every pathfinding ticket complete, open each dedicated feature scene in Unity Play mode and save the Console result or a screenshot as evidence:

1. `AStarPathfindingTest` — `[A* Test] PASS`
2. `PathDebugDisplayTest` — route line/markers appear and refresh after `P` or `R`
3. `ObstaclePathfindingTest` — `[Obstacle Test] SUMMARY PASS`

## Risks and blockers

- The pathfinding and obstacle features are on feature branches, so `main` does not yet contain them.
- The current local workspace has uncommitted Unity changes: `SamplePathfinding.unity`, `EditorBuildSettings.asset`, local editor tooling and `GameManager.unity`. They need review before any broad merge or cleanup.
- `ObstaclePathfindingTest` is intended to be opened directly from the Project window. It is not currently listed in local Build Settings, which is appropriate for a test-only scene.
- The obstacle test uses installed Unity Starter Assets environment prefabs. Their visual scale is test-oriented, not final game art.

## Recommended next-cycle priorities

1. Capture the three Play mode evidence results above and update ticket status truthfully.
2. Merge validated feature branches through `develop` before promoting a tested release to `main`.
3. Decide whether the untracked `GameManager.unity` and editor scene-creation tooling are intentional project assets; commit them separately or remove them deliberately.
4. Extend the pathfinding prototype only after its scene tests remain green: movement integration, NPC use, and richer level geometry.
