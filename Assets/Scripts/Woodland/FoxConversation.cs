using UnityEngine;
using UnityEngine.InputSystem;

// A short patrol and a player-paced conversation. All dialogue is editable on the fox.
[RequireComponent(typeof(Rigidbody))]
public sealed class FoxConversation : MonoBehaviour
{
    public Transform visitor;
    [Min(0.5f)] public float talkDistance = 2.3f;
    [Min(0f)] public float patrolDistance = 1.2f;
    [TextArea] public string[] lines = {
        "Pip! Found another smooth stone for your collection?",
        "The blue ones are my favourites too. There's a whole patch by the creek.",
        "I'll keep a spot for you. Come by whenever you like."
    };

    Rigidbody fox;
    Vector3 home;
    int direction = 1, line = -1;
    float wait;
    bool Near => visitor && (visitor.position - transform.position).sqrMagnitude <= talkDistance * talkDistance;
    public bool Talking => line >= 0;

    void Awake() { fox = GetComponent<Rigidbody>(); home = fox.position; }

    void FixedUpdate()
    {
        if (Near || Talking)
        {
            Vector3 toPlayer = visitor ? visitor.position - fox.position : Vector3.zero;
            Face(toPlayer);
            return;
        }
        if (wait > 0) { wait -= Time.fixedDeltaTime; return; }
        Vector3 end = home + Vector3.right * direction * patrolDistance;
        Vector3 next = Vector3.MoveTowards(fox.position, end, Time.fixedDeltaTime * 0.8f);
        Face(next - fox.position);
        fox.MovePosition(next);
        if ((next - end).sqrMagnitude < 0.0001f) { direction *= -1; wait = 1.5f; }
    }

    void Face(Vector3 heading)
    {
        heading.y = 0;
        if (heading.sqrMagnitude > 0.00001f)
            fox.MoveRotation(Quaternion.RotateTowards(fox.rotation, Quaternion.LookRotation(heading), 300 * Time.fixedDeltaTime));
    }

    void Update()
    {
        if (!Near) { line = -1; return; }
        if (Time.timeScale <= 0) return;
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true ||
            Gamepad.current?.buttonEast.wasPressedThisFrame == true) { line = -1; return; }
        if (Keyboard.current?.eKey.wasPressedThisFrame == true ||
            Mouse.current?.leftButton.wasPressedThisFrame == true ||
            Gamepad.current?.buttonSouth.wasPressedThisFrame == true) Advance();
    }

    public void Advance()
    {
        if (!Near || lines == null || lines.Length == 0) return;
        if (++line >= lines.Length) line = -1;
    }

    void OnGUI()
    {
        float scale = Mathf.Clamp(Screen.height / 800f, 1, 2);
        Matrix4x4 previous = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        float screenWidth = Screen.width / scale;
        float width = Mathf.Min(550, screenWidth - 16);
        GUILayout.BeginArea(new Rect((screenWidth - width) / 2, Screen.height / scale - 110, width, 102), GUI.skin.box);
        if (Talking)
        {
            GUILayout.Label("Rook   ·   " + (line + 1) + "/" + lines.Length);
            GUILayout.Label(lines[line]);
            GUILayout.Label("E / Click / South button    Next        Esc / East button    Close");
        }
        else if (Near) GUILayout.Label("Talk to Rook    E / Left click / South button");
        else GUILayout.Label("Walk up to Rook    WASD / Left stick / D-pad");
        if (!Talking) GUILayout.Label("Look around    Right mouse drag / Right stick");
        GUILayout.EndArea();
        GUI.matrix = previous;
    }
}
