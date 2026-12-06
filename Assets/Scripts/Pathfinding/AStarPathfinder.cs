using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Grid3D))]
public class AStarPathfinder : MonoBehaviour
{
    public enum PathSearchStatus
    {
        NotRun,
        Success,
        InvalidEndpoint,
        NoPath
    }

    [SerializeField] private Vector3Int startCell = new Vector3Int(0, 0, 0);
    [SerializeField] private Vector3Int targetCell = new Vector3Int(7, 0, 7);
    [SerializeField] private bool allowDiagonalMovement;
    [Tooltip("Optional camera used for direct cell selection in isolated test scenes.")]
    [SerializeField] private Camera selectionCamera;
    [Header("Movement Costs")]
    [SerializeField, Min(1)] private int orthogonalCost = 10;
    [SerializeField, Min(1)] private int diagonalCost = 14;

    private Grid3D grid;
    private readonly List<GridNode> path = new List<GridNode>();

    /// <summary>The most recently calculated route, from start to target.</summary>
    public IReadOnlyList<GridNode> CurrentPath => path;
    public bool HasPath { get; private set; }
    public int OrthogonalCost => orthogonalCost;
    public int DiagonalCost => diagonalCost;
    /// <summary>Total configured movement cost of the most recent successful request.</summary>
    public int LastPathCost { get; private set; }
    /// <summary>The clear outcome of the most recent path request.</summary>
    public PathSearchStatus LastSearchStatus { get; private set; } = PathSearchStatus.NotRun;
    /// <summary>Raised whenever the path used by this component is recalculated.</summary>
    public event System.Action<IReadOnlyList<GridNode>> PathChanged;

    private void Start()
    {
        grid = GetComponent<Grid3D>();
        FindPath();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            FindPath();

        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
            ToggleAimedCell();

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            ToggleClickedCell();
    }

    private void ToggleAimedCell()
    {
        Camera camera = GetSelectionCamera();
        if (camera == null)
        {
            Debug.LogWarning("No main camera is available for pathfinding selection.");
            return;
        }

        ToggleCellFromRay(new Ray(camera.transform.position, camera.transform.forward));
    }

    private void ToggleClickedCell()
    {
        Camera camera = GetSelectionCamera();
        if (camera == null)
            return;

        ToggleCellFromRay(camera.ScreenPointToRay(Mouse.current.position.ReadValue()));
    }

    private Camera GetSelectionCamera()
    {
        if (selectionCamera != null)
            return selectionCamera;

        // Test scenes can be opened directly, without the normal scene bootstrap.
        // Fall back to the active rendering camera when a camera tag is unavailable.
        selectionCamera = Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>();
        return selectionCamera;
    }

    private void ToggleCellFromRay(Ray ray)
    {
        if (!Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            Debug.LogWarning("Click a visible grid cell or obstacle to toggle it.");
            return;
        }

        Vector3Int cell = grid.WorldToCell(hit.point);
        if (cell == startCell || cell == targetCell)
        {
            Debug.LogWarning("The start and target cells cannot be changed.");
            return;
        }

        GridNode node = grid.GetNode(cell);
        if (node == null)
            return;

        grid.SetWalkable(cell, !node.IsWalkable);
        Debug.Log($"Cell {cell} is now {(node.IsWalkable ? "walkable" : "blocked")}. Recalculating path.");
        FindPath();
    }

    public void FindPath()
    {
        TryFindPath(startCell, targetCell, path);
        PathChanged?.Invoke(path);
    }

    /// <summary>
    /// Finds a route between two walkable cells. The supplied list is cleared before results are added.
    /// Returns false when either endpoint is invalid or no route exists.
    /// </summary>
    public bool TryFindPath(Vector3Int start, Vector3Int target, List<GridNode> results)
    {
        if (grid == null)
            grid = GetComponent<Grid3D>();

        results.Clear();
        HasPath = false;
        LastPathCost = 0;
        LastSearchStatus = PathSearchStatus.NotRun;
        GridNode startNode = grid.GetNode(start);
        GridNode targetNode = grid.GetNode(target);

        if (startNode == null || targetNode == null || !startNode.IsWalkable || !targetNode.IsWalkable)
        {
            LastSearchStatus = PathSearchStatus.InvalidEndpoint;
            Debug.LogWarning("A* needs walkable start and target cells.");
            return false;
        }

        ResetNodes();
        List<GridNode> openSet = new List<GridNode> { startNode };
        HashSet<GridNode> closedSet = new HashSet<GridNode>();
        startNode.GCost = 0;
        startNode.HCost = GetDistance(startNode, targetNode);

        while (openSet.Count > 0)
        {
            GridNode current = GetLowestCostNode(openSet);
            if (current == targetNode)
            {
                BuildPath(startNode, targetNode, results);
                HasPath = true;
                LastSearchStatus = PathSearchStatus.Success;
                LastPathCost = targetNode.GCost;
                Debug.Log($"A* path found: {results.Count} nodes. Left-click a cell to toggle it, or press R to recalculate.");
                return true;
            }

            openSet.Remove(current);
            closedSet.Add(current);

            foreach (GridNode neighbour in GetNeighbours(current))
            {
                if (!grid.IsWalkable(neighbour.GridPosition) || closedSet.Contains(neighbour))
                    continue;

                int tentativeCost = current.GCost + GetDistance(current, neighbour);
                if (tentativeCost >= neighbour.GCost)
                    continue;

                neighbour.Parent = current;
                neighbour.GCost = tentativeCost;
                neighbour.HCost = GetDistance(neighbour, targetNode);
                if (!openSet.Contains(neighbour))
                    openSet.Add(neighbour);
            }
        }

        LastSearchStatus = PathSearchStatus.NoPath;
        Debug.LogWarning("A* no-path result: the target cannot be reached from the start with the current blocked cells.");
        return false;
    }

    private void ResetNodes()
    {
        Vector3Int size = grid.GridSize;
        for (int x = 0; x < size.x; x++)
            for (int y = 0; y < size.y; y++)
                for (int z = 0; z < size.z; z++)
                    grid.GetNode(new Vector3Int(x, y, z))?.ResetCosts();
    }

    private IEnumerable<GridNode> GetNeighbours(GridNode node)
    {
        int[,] directions = allowDiagonalMovement
            ? new int[,] { { -1, 0 }, { 1, 0 }, { 0, -1 }, { 0, 1 }, { -1, -1 }, { -1, 1 }, { 1, -1 }, { 1, 1 } }
            : new int[,] { { -1, 0 }, { 1, 0 }, { 0, -1 }, { 0, 1 } };

        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int x = directions[i, 0];
            int z = directions[i, 1];
            Vector3Int position = node.GridPosition + new Vector3Int(x, 0, z);

            // A diagonal is only legal when neither side cell is blocked.
            // This prevents paths from passing through the corner of an obstacle.
            if (x != 0 && z != 0 &&
                (!grid.IsWalkable(node.GridPosition + new Vector3Int(x, 0, 0)) ||
                 !grid.IsWalkable(node.GridPosition + new Vector3Int(0, 0, z))))
                continue;

            GridNode neighbour = grid.GetNode(position);
            if (neighbour != null)
                yield return neighbour;
        }
    }

    private static GridNode GetLowestCostNode(List<GridNode> nodes)
    {
        GridNode best = nodes[0];
        for (int i = 1; i < nodes.Count; i++)
            if (nodes[i].FCost < best.FCost || (nodes[i].FCost == best.FCost && nodes[i].HCost < best.HCost))
                best = nodes[i];
        return best;
    }

    private int GetDistance(GridNode a, GridNode b)
    {
        int dx = Mathf.Abs(a.GridPosition.x - b.GridPosition.x);
        int dz = Mathf.Abs(a.GridPosition.z - b.GridPosition.z);
        return allowDiagonalMovement
            ? diagonalCost * Mathf.Min(dx, dz) + orthogonalCost * Mathf.Abs(dx - dz)
            : orthogonalCost * (dx + dz);
    }

    private void OnValidate()
    {
        orthogonalCost = Mathf.Max(1, orthogonalCost);
        diagonalCost = Mathf.Max(1, diagonalCost);
    }

    private static void BuildPath(GridNode start, GridNode end, List<GridNode> results)
    {
        for (GridNode current = end; current != start; current = current.Parent)
            results.Add(current);
        results.Add(start);
        results.Reverse();
    }

    private void OnDrawGizmos()
    {
        Grid3D currentGrid = grid != null ? grid : GetComponent<Grid3D>();
        if (currentGrid == null)
            return;

        DrawCellMarker(currentGrid, startCell, Color.yellow, "PATH START");
        DrawCellMarker(currentGrid, targetCell, Color.magenta, "TARGET");

        if (path.Count < 2)
            return;

        Gizmos.color = Color.cyan;
        for (int i = 0; i < path.Count - 1; i++)
            Gizmos.DrawLine(path[i].WorldPosition + Vector3.up * 0.15f, path[i + 1].WorldPosition + Vector3.up * 0.15f);
    }

    private static void DrawCellMarker(Grid3D currentGrid, Vector3Int cell, Color color, string label)
    {
        GridNode node = currentGrid.GetNode(cell);
        Vector3 worldPosition = node != null
            ? node.WorldPosition
            : currentGrid.transform.position + new Vector3(cell.x + 0.5f, 0.15f, cell.z + 0.5f);
        Gizmos.color = color;
        Gizmos.DrawSphere(worldPosition + Vector3.up * 0.18f, 0.18f);
#if UNITY_EDITOR
        UnityEditor.Handles.Label(worldPosition + Vector3.up * 0.4f, label);
#endif
    }
}
