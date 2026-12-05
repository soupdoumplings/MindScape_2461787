using UnityEngine;

/// <summary>
/// Places the included free Starter Assets environment prefabs on blocked grid cells.
/// Used only by the obstacle-course test scene.
/// </summary>
[RequireComponent(typeof(Grid3D))]
public sealed class StarterAssetObstacleCourse : MonoBehaviour
{
    [SerializeField] private GameObject boxObstaclePrefab;
    [SerializeField] private GameObject wallObstaclePrefab;
    [SerializeField, Min(0.1f)] private float obstacleHeight = 1f;

    private const string ObstacleRootName = "Starter Assets Obstacles";
    private Grid3D grid;

    private void Start()
    {
        grid = GetComponent<Grid3D>();
        grid.WalkabilityChanged += RebuildForChangedCell;
        Rebuild();
    }

    private void OnDestroy()
    {
        if (grid != null)
            grid.WalkabilityChanged -= RebuildForChangedCell;
    }

    private void RebuildForChangedCell(Vector3Int _, bool __)
    {
        Rebuild();
    }

    [ContextMenu("Rebuild Starter Assets Obstacles")]
    public void Rebuild()
    {
        if (grid == null)
            grid = GetComponent<Grid3D>();

        Transform oldRoot = transform.Find(ObstacleRootName);
        if (oldRoot != null)
            Destroy(oldRoot.gameObject);

        if (boxObstaclePrefab == null || wallObstaclePrefab == null)
        {
            Debug.LogError("Assign the included Starter Assets box and wall prefabs to StarterAssetObstacleCourse.");
            return;
        }

        Transform root = new GameObject(ObstacleRootName).transform;
        root.SetParent(transform, false);
        Vector3Int size = grid.GridSize;
        CreateFloor(root, size);

        for (int x = 0; x < size.x; x++)
        for (int z = 0; z < size.z; z++)
        {
            Vector3Int cell = new Vector3Int(x, 0, z);
            if (!grid.IsCellBlocked(cell))
                continue;

            GameObject prefab = (x + z) % 2 == 0 ? boxObstaclePrefab : wallObstaclePrefab;
            GameObject obstacle = Instantiate(prefab, root);
            obstacle.name = $"Blocked obstacle ({x}, {z})";
            obstacle.transform.position = grid.GetCellWorldPosition(cell) + Vector3.up * (obstacleHeight * 0.5f);
            obstacle.transform.localScale = new Vector3(grid.CellSize * 0.85f, obstacleHeight, grid.CellSize * 0.85f);
        }
    }

    private void CreateFloor(Transform root, Vector3Int size)
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Obstacle Course Floor";
        floor.transform.SetParent(root, false);
        floor.transform.position = transform.position + new Vector3(size.x * grid.CellSize * 0.5f, -0.12f, size.z * grid.CellSize * 0.5f);
        floor.transform.localScale = new Vector3(size.x * grid.CellSize, 0.24f, size.z * grid.CellSize);

        MaterialPropertyBlock properties = new MaterialPropertyBlock();
        properties.SetColor("_BaseColor", new Color(0.16f, 0.19f, 0.24f));
        properties.SetColor("_Color", new Color(0.16f, 0.19f, 0.24f));
        floor.GetComponent<Renderer>().SetPropertyBlock(properties);
    }
}
