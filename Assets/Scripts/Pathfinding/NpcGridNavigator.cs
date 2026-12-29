using System.Collections.Generic;
using UnityEngine;

public sealed class NpcGridNavigator : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float speed = 2.5f;
    private readonly List<GridNode> route = new List<GridNode>();
    private Grid3D grid;
    private int next;
    public bool Moving => next < route.Count;

    public bool RequestPath(AStarPathfinder planner, Vector3Int target)
    {
        grid = planner.GetComponent<Grid3D>();
        Vector3 local = (transform.position - grid.transform.position) / grid.CellSize;
        Vector3Int start = Vector3Int.FloorToInt(local);
        next = 0;
        return planner.TryFindPath(start, target, route);
    }

    private void Update()
    {
        if (!Moving)
            return;
        for (int i = next; i < route.Count; i++)
        {
            if (!grid.IsWalkable(route[i].GridPosition))
            {
                route.Clear();
                return;
            }
        }
        Vector3 destination = route[next].WorldPosition;
        transform.position = Vector3.MoveTowards(transform.position, destination, speed * Time.deltaTime);
        if (transform.position == destination)
            next++;
    }
}
