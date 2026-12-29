using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AStarPathfinder))]
public sealed class NpcNavigationDemo : MonoBehaviour
{
    private static readonly Vector3Int Gate = new Vector3Int(3, 0, 4);
    private static readonly Vector3Int Goal = new Vector3Int(7, 0, 7);
    private Grid3D grid;
    private AStarPathfinder planner;
    private NpcGridNavigator npc;
    private string result;

    private void Start()
    {
        grid = GetComponent<Grid3D>();
        planner = GetComponent<AStarPathfinder>();
        var actor = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        actor.name = "NPC courier";
        actor.transform.localScale = Vector3.one * 0.65f;
        actor.GetComponent<Collider>().enabled = false;
        npc = actor.AddComponent<NpcGridNavigator>();
        Run(1);
    }

    public void Run(int scenario)
    {
        npc.transform.position = grid.GetCellWorldPosition(Vector3Int.zero);
        grid.SetWalkable(Gate, scenario != 3);
        npc.RequestPath(planner, scenario == 2 ? new Vector3Int(3, 0, 0) : Goal);
        result = planner.LastSearchStatus.ToString();
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        if (keyboard.digit1Key.wasPressedThisFrame) Run(1);
        if (keyboard.digit2Key.wasPressedThisFrame) Run(2);
        if (keyboard.digit3Key.wasPressedThisFrame) Run(3);
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(12, 12, 380, 58),
            $"NPC courier   |   {result}\n1  Open gate     2  Blocked target     3  Closed gate");
    }
}
