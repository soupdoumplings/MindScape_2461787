using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Runs the representative A* checks in AStarPathfindingTest.unity.
/// It is deliberately attached only to that feature scene, never to gameplay.
/// </summary>
[RequireComponent(typeof(Grid3D), typeof(AStarPathfinder))]
public class AStarPathfindingTestRunner : MonoBehaviour
{
    private static readonly Vector3Int StartCell = new Vector3Int(0, 0, 0);
    private static readonly Vector3Int TargetCell = new Vector3Int(7, 0, 7);
    private static readonly Vector3Int Gate = new Vector3Int(3, 0, 4);

    private Grid3D grid;
    private AStarPathfinder pathfinder;

    private IEnumerator Start()
    {
        // Let Grid3D and AStarPathfinder finish their normal scene setup first.
        yield return null;

        grid = GetComponent<Grid3D>();
        pathfinder = GetComponent<AStarPathfinder>();

        List<GridNode> route = new List<GridNode>();
        bool routeFound = pathfinder.TryFindPath(StartCell, TargetCell, route);
        bool routeIsValid = routeFound && IsValidWalkableRoute(route);
        bool costIsCorrect = pathfinder.LastPathCost == (route.Count - 1) * pathfinder.OrthogonalCost;
        LogRouteCalculation(route);

        // The barrier is complete once its single gate closes, so no route can exist.
        grid.SetWalkable(Gate, false);
        bool noRouteFound = !pathfinder.TryFindPath(StartCell, TargetCell, route);
        bool noPathIsReported = pathfinder.LastSearchStatus == AStarPathfinder.PathSearchStatus.NoPath;
        grid.SetWalkable(Gate, true);
        pathfinder.FindPath();

        if (routeIsValid && costIsCorrect && noRouteFound && noPathIsReported)
            Debug.Log("[A* Test] PASS: valid route, blocked-cell avoidance, movement cost, and no-path result verified.");
        else
            Debug.LogError($"[A* Test] FAILED: routeValid={routeIsValid}, costCorrect={costIsCorrect}, noRoute={noRouteFound}, noPathStatus={noPathIsReported}.");
    }

    private void LogRouteCalculation(List<GridNode> route)
    {
        if (route.Count == 0)
        {
            Debug.Log("[A* Calculation] No route was produced.");
            return;
        }

        Debug.Log($"[A* Calculation] Route has {route.Count} nodes and costs {pathfinder.LastPathCost}. " +
                  $"Orthogonal movement costs {pathfinder.OrthogonalCost} per cell.");

        for (int index = 0; index < route.Count; index++)
        {
            GridNode node = route[index];
            string parent = node.Parent == null ? "none" : node.Parent.GridPosition.ToString();
            Debug.Log($"[A* Calculation] Step {index}: cell {node.GridPosition}, " +
                      $"G={node.GCost}, H={node.HCost}, F={node.FCost}, parent={parent}.");
        }
    }

    private bool IsValidWalkableRoute(List<GridNode> route)
    {
        if (route.Count < 2 || route[0].GridPosition != StartCell || route[route.Count - 1].GridPosition != TargetCell)
            return false;

        for (int index = 0; index < route.Count; index++)
        {
            if (!grid.IsWalkable(route[index].GridPosition))
                return false;

            if (index == 0)
                continue;

            Vector3Int difference = route[index].GridPosition - route[index - 1].GridPosition;
            if (Mathf.Abs(difference.x) + Mathf.Abs(difference.y) + Mathf.Abs(difference.z) != 1)
                return false;
        }

        return true;
    }
}
