using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Verifies that the visible obstacle-course route never includes a blocked cell.</summary>
[RequireComponent(typeof(Grid3D), typeof(AStarPathfinder))]
public sealed class ObstaclePathfindingTestRunner : MonoBehaviour
{
    private static readonly Vector3Int CourseGate = new Vector3Int(3, 0, 4);

    private Grid3D grid;
    private AStarPathfinder pathfinder;

    private IEnumerator Start()
    {
        // The pathfinder and visual obstacle course initialize in Start too.
        yield return null;

        grid = GetComponent<Grid3D>();
        pathfinder = GetComponent<AStarPathfinder>();
        IReadOnlyList<GridNode> route = pathfinder.CurrentPath;
        bool routeAvoidsBlockedCells = pathfinder.HasPath && route.Count > 1;

        for (int index = 0; index < route.Count && routeAvoidsBlockedCells; index++)
            routeAvoidsBlockedCells = grid.IsWalkable(route[index].GridPosition);

        if (routeAvoidsBlockedCells)
            Debug.Log($"[Obstacle Test] PASS: {route.Count} route nodes avoid all {grid.BlockedCellCount} Starter Assets obstacles.");
        else
            Debug.LogError("[Obstacle Test] FAILED: route is missing or includes a blocked obstacle cell.");

        // This completes the first wall. A* must return its explicit no-path result.
        grid.SetWalkable(CourseGate, false);
        pathfinder.FindPath();
        bool unreachableTargetHandled = !pathfinder.HasPath &&
                                       pathfinder.LastSearchStatus == AStarPathfinder.PathSearchStatus.NoPath;
        grid.SetWalkable(CourseGate, true);
        pathfinder.FindPath();

        if (unreachableTargetHandled)
            Debug.Log("[Obstacle Test] PASS: closing the course gate returns the expected NoPath result.");
        else
            Debug.LogError("[Obstacle Test] FAILED: closing the course gate did not return NoPath.");

        if (routeAvoidsBlockedCells && unreachableTargetHandled)
            Debug.Log("[Obstacle Test] SUMMARY PASS: representative 10x10 Starter Assets obstacle grid passed all pathfinding checks.");
    }
}
