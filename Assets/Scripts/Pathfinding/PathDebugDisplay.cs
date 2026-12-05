using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Draws the latest A* route in Play mode. Attach it only in a debug/test scene.
/// </summary>
[RequireComponent(typeof(AStarPathfinder))]
public sealed class PathDebugDisplay : MonoBehaviour
{
    [SerializeField] private Color routeColor = Color.cyan;
    [SerializeField, Min(0.01f)] private float lineWidth = 0.08f;
    [SerializeField, Min(0f)] private float heightAboveGrid = 0.18f;

    private AStarPathfinder pathfinder;
    private LineRenderer routeLine;
    private Material routeMaterial;

    private void Awake()
    {
        pathfinder = GetComponent<AStarPathfinder>();
        routeLine = gameObject.AddComponent<LineRenderer>();
        routeLine.useWorldSpace = true;
        routeLine.startWidth = lineWidth;
        routeLine.endWidth = lineWidth;
        routeLine.startColor = routeColor;
        routeLine.endColor = routeColor;
        routeLine.numCapVertices = 4;

        Shader shader = Shader.Find("Sprites/Default");
        if (shader != null)
        {
            routeMaterial = new Material(shader);
            routeLine.material = routeMaterial;
        }
    }

    private void Start()
    {
        RefreshRoute(pathfinder.CurrentPath);
    }

    private void OnEnable()
    {
        if (pathfinder == null)
            pathfinder = GetComponent<AStarPathfinder>();

        pathfinder.PathChanged += RefreshRoute;
    }

    private void OnDisable()
    {
        if (pathfinder != null)
            pathfinder.PathChanged -= RefreshRoute;
    }

    private void OnDestroy()
    {
        if (routeMaterial != null)
            Destroy(routeMaterial);
    }

    private void RefreshRoute(IReadOnlyList<GridNode> route)
    {
        routeLine.positionCount = route == null ? 0 : route.Count;
        if (route == null)
            return;

        for (int index = 0; index < route.Count; index++)
            routeLine.SetPosition(index, route[index].WorldPosition + Vector3.up * heightAboveGrid);
    }
}
