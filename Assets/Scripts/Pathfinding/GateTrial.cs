using UnityEngine;
using UnityEngine.InputSystem;

// Isolated demonstration. A two-choice prompt exercises success, failure and retry.
public sealed class GateTrial : MonoBehaviour
{
    public Grid3D grid;
    public GridPlayerMover player;
    private PuzzleStation station;
    private GameObject gate;
    private Material paint;
    private readonly Vector3Int entry = new(1,0,2);
    private readonly Vector3Int exit = new(2,0,2);

    private void Start()
    {
        station = gameObject.AddComponent<PuzzleStation>();
        station.player = player;
        station.cell = entry;
        station.correctChoice = 2;
        paint = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        Paint(player.gameObject, Color.white);
        Marker(grid.GetCellWorldPosition(entry) - Vector3.up * .38f,
            new Vector3(.85f,.04f,.85f), new Color(.05f,.65f,.9f));
        gate = Marker((grid.GetCellWorldPosition(entry) + grid.GetCellWorldPosition(exit)) / 2,
            new Vector3(.12f,1f,.95f), new Color(1f,.55f,.04f));
        station.solved.AddListener(() => {
            grid.SetWalkable(exit, true);
            gate.SetActive(false);
        });
    }

    private GameObject Marker(Vector3 position, Vector3 size, Color tint)
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.transform.SetParent(transform);
        cube.transform.position = position;
        cube.transform.localScale = size;
        Paint(cube, tint);
        return cube;
    }

    private void Paint(GameObject obj, Color tint)
    {
        var renderer = obj.GetComponent<Renderer>();
        renderer.sharedMaterial = paint;
        var block = new MaterialPropertyBlock();
        block.SetColor("_BaseColor", tint);
        renderer.SetPropertyBlock(block);
    }

    private void OnDestroy() { if (paint != null) Destroy(paint); }

    private void Update()
    {
        if (Time.timeScale <= 0) return;
        var k = Keyboard.current;
        var pad = Gamepad.current;
        if (!station.Active)
        {
            if (k?.eKey.wasPressedThisFrame == true || pad?.buttonSouth.wasPressedThisFrame == true)
                station.Begin();
        }
        else if (k?.escapeKey.wasPressedThisFrame == true || pad?.buttonEast.wasPressedThisFrame == true)
            station.Cancel();
        else if (k?.digit1Key.wasPressedThisFrame == true || pad?.buttonWest.wasPressedThisFrame == true)
            station.Submit(1);
        else if (k?.digit2Key.wasPressedThisFrame == true || pad?.buttonNorth.wasPressedThisFrame == true)
            station.Submit(2);
    }

    private void OnDisable()
    {
        if (station != null) station.Cancel();
    }

    private void OnGUI()
    {
        if (station == null) return;
        string hint = station.Solved ? "Correct! Gate open. Cross with D or D-pad right." :
            station.Active ? "2, 4, 6, ?     [1 / West] 7     [2 / North] 8     [Esc / East] Cancel" :
            station.Available ? "E / South to inspect the gate" :
            "Use WASD or the D-pad to reach the blue tile";
        string title = station.Active && station.Mistakes > 0
            ? "Try again. Add two each time. The gate is still locked."
            : "MINDSCAPE    /    Gate trial";
        GUI.Box(new Rect(12,12,Screen.width-24,62), title + "\n" + hint);
    }
}
