using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>A short, untimed walk through the startup maze.</summary>
[RequireComponent(typeof(Grid3D))]
[DefaultExecutionOrder(100)]
public sealed class LanternTrail : MonoBehaviour
{
    private readonly Vector3Int[] stops = {
        new(2,0,4), new(7,0,8), new(13,0,13)
    };
    private readonly List<Vector3Int> route = new();
    private readonly Color gold = new(1f,.69f,.21f);
    private Grid3D grid;
    private CharacterController player;
    private Transform lamp;
    private Canvas menu;
    private bool restoreMenu;
    private Material lightMaterial, stone;
    private LineRenderer thread;
    private Vector3Int lastCell;
    private int lit;
    private bool dirty = true;
    private bool repaint = true;
    private float messageUntil;
    private GUIStyle title, caption;

    private void Start()
    {
        grid = GetComponent<Grid3D>();
        var reader = GetComponentInChildren<PlayerMotionReader>();
        if (reader == null || !reader.TryGetComponent(out player))
        {
            Debug.LogWarning("Lantern trail requires the scene player.", this);
            enabled = false;
            return;
        }

        // Give the capsule clearance at single-cell doorways in this maze.
        player.radius = Mathf.Min(player.radius, grid.CellSize * .34f);
        var capsule = player.GetComponentInChildren<CapsuleCollider>();
        if (capsule != null) capsule.radius = Mathf.Min(capsule.radius, player.radius);
        var navigation = FindAnyObjectByType<GameMenu>();
        if (navigation != null) menu = navigation.GetComponentInChildren<Canvas>();
        if (menu != null)
        {
            restoreMenu = menu.enabled;
            menu.enabled = false;
        }
        var debug = GetComponent<GridDebugView>();
        if (debug != null) debug.SetVisible(false);
        lightMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        lightMaterial.color = gold;
        stone = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        thread = gameObject.AddComponent<LineRenderer>();
        thread.sharedMaterial = lightMaterial;
        thread.useWorldSpace = true;
        thread.widthMultiplier = .042f;
        thread.numCornerVertices = 4;
        thread.numCapVertices = 4;
        thread.positionCount = 0;
        lamp = new GameObject("Waylight").transform;
        lamp.SetParent(transform, false);
        Shape(PrimitiveType.Sphere, 0, new Vector3(.23f,.36f,.23f));
        Shape(PrimitiveType.Cylinder, .21f, new Vector3(.32f,.025f,.32f));
        Shape(PrimitiveType.Cylinder, -.21f, new Vector3(.32f,.025f,.32f));
        var glow = lamp.gameObject.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = gold;
        glow.range = 3f;
        glow.intensity = 2f;
        grid.WalkabilityChanged += Changed;
    }

    private void Shape(PrimitiveType type, float height, Vector3 size)
    {
        var part = GameObject.CreatePrimitive(type);
        part.GetComponent<Collider>().enabled = false;
        part.transform.SetParent(lamp, false);
        part.transform.localPosition = Vector3.up * height;
        part.transform.localScale = size;
        part.GetComponent<Renderer>().sharedMaterial = lightMaterial;
    }

    private void Changed(Vector3Int cell, bool open) => repaint = dirty = true;

    private void Update()
    {
        if (player == null || Time.timeScale <= 0) return;
        if (menu != null && Keyboard.current?.tabKey.wasPressedThisFrame == true)
        {
            menu.enabled = !menu.enabled;
            Cursor.lockState = menu.enabled ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = menu.enabled;
        }
        if (repaint)
        {
            repaint = false;
            PaintBoard();
        }
        bool reset = Keyboard.current?.tKey.wasPressedThisFrame == true ||
                     Gamepad.current?.selectButton.wasPressedThisFrame == true;
        if (reset || player.transform.position.y < transform.position.y - 2)
        {
            if (reset && lit == stops.Length) lit = 0;
            int checkpoint = lit;
            while (checkpoint > 0 && !grid.IsWalkable(stops[checkpoint - 1])) checkpoint--;
            Vector3Int spawn = checkpoint == 0 ? Vector3Int.zero : stops[checkpoint - 1];
            player.enabled = false;
            player.transform.position = grid.GetCellWorldPosition(spawn) - Vector3.up * .29f;
            player.enabled = true;
            dirty = true;
            messageUntil = 0;
        }
        if (lit == stops.Length) return;
        Vector3 local = (player.transform.position - transform.position) / grid.CellSize;
        var cell = new Vector3Int(Mathf.FloorToInt(local.x), 0, Mathf.FloorToInt(local.z));
        if (cell == stops[lit] && grid.IsWalkable(cell) && local.y >= 0 && local.y < 2.5f)
        {
            lit++;
            messageUntil = Time.time + 1.6f;
            dirty = true;
            if (lit == stops.Length)
            {
                lamp.gameObject.SetActive(false);
                thread.positionCount = 0;
                return;
            }
        }
        Vector3Int target = stops[lit];
        lamp.gameObject.SetActive(grid.IsWalkable(target));
        lamp.position = grid.GetCellWorldPosition(target) +
            Vector3.up * (.66f + .065f * Mathf.Sin(Time.time * 2f));
        if (!dirty && cell == lastCell) return;
        dirty = false;
        lastCell = cell;
        Trace(grid, cell, target, route);
        thread.positionCount = route.Count;
        for (int i = 0; i < route.Count; i++)
            thread.SetPosition(i, grid.GetCellWorldPosition(route[i]) - Vector3.up * .36f);
    }

    // Keep the hint independent of the seeker's mutable A* costs and parents.
    public static void Trace(Grid3D board, Vector3Int from, Vector3Int to, List<Vector3Int> path)
    {
        path.Clear();
        if (!board.IsWalkable(from) || !board.IsWalkable(to)) return;
        var frontier = new Queue<Vector3Int>();
        var previous = new Dictionary<Vector3Int,Vector3Int> { [from] = from };
        frontier.Enqueue(from);
        while (frontier.Count > 0)
        {
            var cell = frontier.Dequeue();
            if (cell == to)
            {
                for (; cell != from; cell = previous[cell]) path.Add(cell);
                path.Add(from);
                path.Reverse();
                return;
            }
            foreach (var node in board.GetNeighbours(cell))
            {
                var next = node.GridPosition;
                if (next.y != from.y || !node.IsWalkable || previous.ContainsKey(next)) continue;
                previous.Add(next, cell);
                frontier.Enqueue(next);
            }
        }
    }

    private void PaintBoard()
    {
        var block = new MaterialPropertyBlock();
        foreach (var r in GetComponentsInChildren<MeshRenderer>())
        {
            bool tile = r.name.StartsWith("Cell_");
            bool wall = r.name.StartsWith("Obstacle_");
            if (!wall && !tile && r.name != "Physical Floor") continue;
            r.sharedMaterial = stone;
            var cell = grid.WorldToCell(r.transform.position);
            Color tint = wall || grid.IsCellBlocked(cell) ? new Color(.17f,.23f,.32f) :
                ((cell.x + cell.z) % 2 == 0 ? new Color(.22f,.39f,.38f) : new Color(.24f,.42f,.40f));
            if (!wall && !tile) tint = new Color(.09f,.16f,.19f);
            block.SetColor("_BaseColor", tint);
            r.SetPropertyBlock(block);
        }
    }

    private string NextTurn()
    {
        if (route.Count < 2) return "Step into the light";
        Vector3 step = (Vector3)(route[1] - route[0]);
        float angle = Vector3.SignedAngle(player.transform.forward, step, Vector3.up);
        if (Mathf.Abs(angle) > 140f) return "Turn around";
        if (angle > 40f) return "Turn right";
        if (angle < -40f) return "Turn left";
        return "Straight ahead";
    }

    private void OnGUI()
    {
        if (player == null) return;
        title ??= new GUIStyle(GUI.skin.label) { fontSize = 19, fontStyle = FontStyle.Bold };
        caption ??= new GUIStyle(GUI.skin.label) { fontSize = 14 };
        title.normal.textColor = gold;
        caption.normal.textColor = Color.white;
        bool done = lit == stops.Length;
        string hint = done ? "All three lanterns are glowing." :
            route.Count == 0 ? "Path blocked. Aim at a wall and press P" :
            Time.time < messageUntil ? "Lantern lit! Checkpoint saved" : NextTurn() + "   /   Follow the gold trail";
        var old = GUI.color;
        float x = Mathf.Max(0, Screen.width - 322);
        GUI.color = new Color(.025f,.067f,.10f,.94f);
        GUI.DrawTexture(new Rect(x,18,304,100), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(x+16,25,285,28), done ? "Trail complete" : $"Lantern trail     {lit} / 3", title);
        GUI.Label(new Rect(x+16,55,285,24), hint, caption);
        GUI.Label(new Rect(x+16,80,285,24), (done ? "T / Select   Replay" : "T / Select   Checkpoint") + (menu != null ? "     Tab   Menu" : ""), caption);
        GUI.color = old;
    }

    private void OnDestroy()
    {
        if (menu != null)
        {
            menu.enabled = restoreMenu;
            if (restoreMenu)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
        if (grid != null) grid.WalkabilityChanged -= Changed;
        if (stone != null) Destroy(stone);
        if (lightMaterial != null) Destroy(lightMaterial);
    }
}
