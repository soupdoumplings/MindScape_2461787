using UnityEngine;
using UnityEngine.InputSystem;

internal sealed class SchoolCaption
{
    readonly Rect[] buttons = new Rect[3];
    static readonly Color Ink = new(.048f,.069f,.115f,.94f);
    static readonly Color Paper = new(.965f,.94f,.862f);
    static readonly Color Gold = new(1,.813f,.5f);
    SchoolLesson.Beat displayed;
    GUIStyle label, dialogue, action;
    static float Scale => Mathf.Max(.01f, Mathf.Min(Screen.width/1000f, Screen.height/720f));

    static Vector2 Pointer()
    {
        if (Mouse.current == null) return Vector2.negativeInfinity;
        var point = Mouse.current.position.ReadValue();
        return new Vector2(point.x, Screen.height-point.y) / Scale;
    }

    public int Click(SchoolLesson.Beat beat, int count)
    {
        if (beat != displayed || Mouse.current?.leftButton.wasPressedThisFrame != true) return -1;
        Vector2 point = Pointer();
        for (int i = 0; i < count; i++)
            if (buttons[i].Contains(point)) return i;
        return -1;
    }

    static GUIStyle Style(int size, Color colour, bool bold = false) => new(GUI.skin.label)
    {
        fontSize = size, normal = { textColor = colour }, wordWrap = true,
        fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
        alignment = TextAnchor.MiddleLeft
    };

    static void Fill(Rect rect, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    public void Draw(SchoolLesson lesson)
    {
        if (Event.current.type != EventType.Repaint) return;
        label ??= Style(14, Gold, true);
        dialogue ??= Style(21, Paper);
        action ??= Style(16, Ink, true);
        action.alignment = TextAnchor.MiddleCenter;
        var matrix = GUI.matrix;
        var tint = GUI.color;
        GUI.matrix = Matrix4x4.Scale(new Vector3(Scale,Scale,1));
        float x = Screen.width/Scale/2 - 420;
        float y = Screen.height/Scale - 176;
        var (speaker, line) = lesson.Caption;
        displayed = lesson.Current;
        Fill(new Rect(x,y,840,152), Ink);
        Fill(new Rect(x,y,4,152), Gold);
        GUI.Label(new Rect(x+24,y+10,190,22), speaker, label);
        GUI.Label(new Rect(x+24,y+30,792,60), line, dialogue);
        GUI.Label(new Rect(x+295,y+10,530,22),
            "RMB / right stick   Look       M   Motion " + (lesson.ReducedMotion ? "off" : "on") +
            "       Esc   Menu", label);

        bool pad = Gamepad.current != null;
        var options = lesson.Options;
        float width = Mathf.Min(256, 792f/options.Length-8);
        for (int i = 0; i < options.Length; i++)
        {
            var rect = new Rect(x+24+i*(width+10), y+96, width, 40);
            buttons[i] = rect;
            Fill(rect, i == 0 || rect.Contains(Pointer()) ? Gold : Paper);
            string key = pad ? (i==0 ? "South" : i==1 ? "West" : "North")
                             : (i==0 ? "E" : (i+1).ToString());
            GUI.Label(rect, key+"   "+options[i], action);
        }
        GUI.matrix = matrix;
        GUI.color = tint;
    }
}
