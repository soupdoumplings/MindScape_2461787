using UnityEngine;
using UnityEngine.InputSystem;
using Beat = BirthdayDemo.Beat;

public sealed class BirthdayOverlay
{
    static readonly Color Ink = new(.055f,.043f,.095f);
    static readonly Color Honey = new(1,.82f,.52f);
    GUIStyle caption, detail, button;
    readonly Rect[] actions = new Rect[3];
    Beat displayed;
    readonly Texture2D shade;

    public BirthdayOverlay()
    {
        shade = new Texture2D(1,64,TextureFormat.RGBA32,false) {wrapMode = TextureWrapMode.Clamp};
        for (int i=0;i<64;i++)
            shade.SetPixel(0,i,new Color(Ink.r,Ink.g,Ink.b,.9f*Mathf.SmoothStep(1,0,i/63f)));
        shade.Apply(false,true);
    }

    public void Dispose() => Object.Destroy(shade);
    static float Scale => Mathf.Min(Screen.width/960f, Screen.height/720f);

    static Vector2 Pointer()
    {
        if (Mouse.current == null) return new Vector2(-1,-1);
        var p = Mouse.current.position.ReadValue();
        return new Vector2(p.x,Screen.height-p.y) / Mathf.Max(.001f,Scale);
    }

    public int Click(Beat current)
    {
        if (current != displayed || Mouse.current?.leftButton.wasPressedThisFrame != true) return -1;
        Vector2 p = Pointer();
        for (int i=0; i<actions.Length; i++)
            if (actions[i].Contains(p)) return i;
        return -1;
    }

    static void Fill(Rect rect, Color tint)
    {
        var old = GUI.color;
        GUI.color = tint;
        GUI.DrawTexture(rect,Texture2D.whiteTexture);
        GUI.color = old;
    }

    static GUIStyle Text(int size, Color colour, FontStyle font)
    {
        var style = new GUIStyle(GUI.skin.label)
        {
            fontSize = size, alignment = TextAnchor.MiddleCenter, wordWrap = true,
            padding = new RectOffset(0,0,0,0), fontStyle = font
        };
        style.normal.textColor = colour;
        return style;
    }

    void ActionButton(float centre,float y,string title,int id)
    {
        var rect = new Rect(centre-128,y,256,42);
        actions[id] = rect;
        bool hover = rect.Contains(Pointer());
        button.normal.textColor = hover ? Ink : Color.white;
        Fill(rect,hover ? Honey : new Color(1,1,1,.11f));
        GUI.Label(rect,title,button);
    }

    public void Draw(Beat beat,int lit,bool near,bool reduced,bool assisting,float fade)
    {
        if (Event.current.type != EventType.Repaint || Scale <= 0) return;
        displayed = beat;
        System.Array.Clear(actions,0,actions.Length);
        caption ??= Text(24,Color.white,FontStyle.Normal);
        detail ??= Text(15,Honey,FontStyle.Bold);
        button ??= Text(16,Color.white,FontStyle.Bold);
        float w = Screen.width/Scale, h = Screen.height/Scale;
        var old = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(Scale,Scale,1));
        if (beat != Beat.Shift)
        {
            GUI.DrawTexture(new Rect(0,h-230,w,230),shade);
            string controls = reduced ? "M   Restore motion" : "M   Less motion";
            var hint = new Rect(w-496,18,476,32);
            Fill(hint,new Color(Ink.r,Ink.g,Ink.b,.68f));
            GUI.Label(hint,"Look   Hold RMB or right stick      "+controls+"      Esc   Menu",detail);

            var (who,line,action) = beat switch
            {
                Beat.Cake => ("P I P", "Mum, why is there a blue potato on my cake?", "Next"),
                Beat.Lights => ("M U M", "That’s a very expensive sapphire, thank you. Lights out, everyone!", "Next"),
                Beat.Crowd => ("P I P", "But presents come before dark. Everyone’s looking at me…", "Close my eyes"),
                Beat.Garden => ("E M B E R", "Too much? Light a path. I’ll wait until you ask me to come closer.", "Start"),
                Beat.Trail => ($"L I G H T S      {lit} / 3", assisting ? "Following the lights…" :
                    lit == 3 ? "Follow the last gold light home." :
                    "Walk to the gold diamond with WASD, arrows or the left stick.", assisting ? "" : "Guide me"),
                Beat.Invite => ("E M B E R", "Where would you like me to be?", ""),
                Beat.Wait => ("E M B E R", "Take your time. I’ll be right here.", "I’m ready"),
                Beat.Approach => ("P I P", "There. Follow the little lights.", ""),
                Beat.Knock => ("TWO SOFT TAPS", "Room for one more?", "Open my eyes"),
                Beat.Answer => ("P I P", near ? "You can sit beside me, Mum." : "Can you stay right there, Mum?", "Next"),
                Beat.Smile => ("M U M", near ? "Of course. And the potato bit is yours." : "Right here. You can have the potato bit.", "Next"),
                Beat.Stone => ("P I P", "Dad used to tap twice, too.", "Next"),
                _ => ("M U M", "I know. He taught me.", "Replay")
            };
            float x = w*.5f;
            GUI.Label(new Rect(x-250,h-153,500,24),who,detail);
            GUI.Label(new Rect(x-445,h-129,890,62),line,caption);
            if (beat == Beat.Invite)
            {
                ActionButton(x-272,h-62,"E  /  A     Beside me",0);
                ActionButton(x,h-62,"2  /  X     A little further",1);
                ActionButton(x+272,h-62,"3  /  Y     A minute alone",2);
            }
            else if (action.Length != 0)
                ActionButton(x,h-62,"E  /  A     "+action,0);
        }
        if (fade > 0)
        {
            float lid = Mathf.Ceil(h*.5f*Mathf.SmoothStep(0,1,fade));
            Fill(new Rect(0,0,w,lid),Ink);
            Fill(new Rect(0,h-lid,w,lid),Ink);
        }
        GUI.matrix = old;
    }
}
