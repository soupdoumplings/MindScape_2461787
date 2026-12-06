using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Draws the latest A* route in Play mode. Attach it only in a debug/test scene.
/// </summary>
[RequireComponent(typeof(AStarPathfinder))]
public sealed class PathDebugDisplay : MonoBehaviour
{
    [SerializeField] private Color routeColor = Color.cyan;
    [SerializeField] private Color nodeColor = Color.yellow;
    [SerializeField, Min(0.01f)] private float lineWidth = 0.08f;
    [SerializeField, Min(0f)] private float heightAboveGrid = 0.18f;
    [SerializeField, Min(0.01f)] private float nodeMarkerSize = 0.16f;

    private AStarPathfinder pathfinder;
    private LineRenderer routeLine;
    private Material routeMaterial;
    private readonly List<GameObject> nodeMarkers = new List<GameObject>();
    private int refreshCount;
    private int displayedNodeCount;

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

        foreach (GameObject marker in nodeMarkers)
            if (marker != null)
                Destroy(marker);
    }

    private void RefreshRoute(IReadOnlyList<GridNode> route)
    {
        routeLine.positionCount = route == null ? 0 : route.Count;
        refreshCount++;
        displayedNodeCount = route == null ? 0 : route.Count;
        if (route == null)
            return;

        for (int index = 0; index < route.Count; index++)
            routeLine.SetPosition(index, route[index].WorldPosition + Vector3.up * heightAboveGrid);

        RefreshNodeMarkers(route);
    }

    private void RefreshNodeMarkers(IReadOnlyList<GridNode> route)
    {
        while (nodeMarkers.Count < route.Count)
            nodeMarkers.Add(CreateNodeMarker(nodeMarkers.Count));

        for (int index = 0; index < nodeMarkers.Count; index++)
        {
            bool isPartOfRoute = index < route.Count;
            GameObject marker = nodeMarkers[index];
            marker.SetActive(isPartOfRoute);
            if (isPartOfRoute)
                marker.transform.position = route[index].WorldPosition + Vector3.up * heightAboveGrid;
        }
    }

    private GameObject CreateNodeMarker(int index)
    {
        GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        marker.name = $"Path Node {index}";
        marker.transform.SetParent(transform, false);
        marker.transform.localScale = Vector3.one * nodeMarkerSize;

        Collider markerCollider = marker.GetComponent<Collider>();
        if (markerCollider != null)
            Destroy(markerCollider);

        Renderer markerRenderer = marker.GetComponent<Renderer>();
        MaterialPropertyBlock properties = new MaterialPropertyBlock();
        properties.SetColor("_BaseColor", nodeColor);
        properties.SetColor("_Color", nodeColor);
        markerRenderer.SetPropertyBlock(properties);
        return marker;
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(20f, 20f, 360f, 92f), "Path Debug Display");
        GUI.Label(new Rect(38f, 50f, 330f, 20f), $"Route: {pathfinder.LastSearchStatus}  |  Nodes: {displayedNodeCount}");
        GUI.Label(new Rect(38f, 72f, 330f, 20f), $"Display refreshes: {refreshCount}");
        GUI.Label(new Rect(38f, 94f, 330f, 20f), "Left-click: toggle cell   R: recalculate");
    }
}
