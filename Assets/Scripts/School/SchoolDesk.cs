using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Geometry is in metres relative to Pip's fixed camera in the Blender classroom.
public sealed class SchoolDesk : MonoBehaviour
{
    readonly Dictionary<string, Material> materials = new();
    Transform room;
    GameObject sheet, roof;
    readonly List<(Transform mark, Vector3 start, float length)> strokes = new();
    float progress;
    public bool BluePaper => sheet.activeSelf;
    public bool Drawing => roof.activeSelf;

    void Awake()
    {
        room = new GameObject("Monday morning").transform;
        room.position = transform.position;
        var backdrop = new Material(Resources.Load<Shader>("Kalpana/KitchenView"));
        var image = Resources.Load<Texture2D>("Kalpana/Classroom");
        backdrop.SetTexture("_Day", image);
        backdrop.SetTexture("_Dusk", image);
        materials.Add("Classroom", backdrop);
        Part(PrimitiveType.Sphere, "Classroom", room, Vector3.zero, Vector3.one * 48, backdrop);

        var ink = new Material(Resources.Load<Shader>("Kalpana/FaceInk"));
        materials.Add("Ink", ink);
        // Only faces turned towards the seat get a mark. All figures have featureless profiles.
        Mark("Miss Vale", -1.28f, 3.864f, 1.576f);
        Mark("At the next desk", .99624f, 1.493f, 1.048f);
        Mark("Back left", -1.186f, -1.496f, 1.048f);
        Mark("Back right", 1.186f, -1.496f, 1.048f);

        void Mark(string name, float x, float forward, float height)
        {
            var offset = new Vector3(x, height - 1.1f, forward);
            var mask = Part(PrimitiveType.Quad, name, room, offset, new Vector3(.298f,.32f,1), ink);
            mask.transform.rotation = Quaternion.LookRotation(offset, Vector3.up);
        }

        Box("Paper shadow", room, 0, -.396f, .46f, .308f, .001f, .218f, "53493D");
        Box("Tray", room, 0, -.392f, .46f, .304f, .007f, .215f, "D5CAAE");
        Box("Page", room, 0, -.388f, .46f, .301f, .001f, .212f, "F8EDCD");
        sheet = Box("Blue page", room, 0, -.386f, .46f, .301f, .001f, .212f, "84BDCE");
        roof = new GameObject("First memory");
        roof.transform.SetParent(sheet.transform.parent, false);
        // Draw the roof in slightly overlapping pencil strokes.
        for (int n = 0; n < 6; n++)
        {
            float h = .49f + n * .0026f;
            Stroke(-.092f + n*.001f,h,.007f,h+.04f,n);
            Stroke(.006f,h+.04f,.095f - n*.001f,h+.001f,n);
        }
        var pencil = new GameObject("Pencil").transform;
        pencil.SetParent(room, false);
        pencil.localPosition = new Vector3(.218f,-.39f,.444f);
        pencil.localRotation = Quaternion.Euler(0, -13, 0);
        Box("Shadow", pencil, .003f,-.006f,0,.013f,.001f,.186f,"564435");
        Box("Ochre", pencil, 0,0,0,.01f,.01f,.157f,"D58A26");
        Box("Highlight", pencil, -.002f,.0051f,0,.003f,.0002f,.157f,"F6C648");
        Box("Metal", pencil, 0,0,-.084f,.011f,.011f,.012f,"BEBAB1");
        Box("Eraser", pencil, 0,0,-.096f,.01f,.01f,.012f,"C55C53");
        Box("Wood", pencil, 0,0,.084f,.007f,.007f,.011f,"DBB57B");
        Box("Graphite", pencil, 0,0,.092f,.003f,.003f,.006f,"262332");
    }

    void Stroke(float x, float z, float endX, float endZ, int n)
    {
        var delta = new Vector2(endX-x, endZ-z);
        var mark = Box("Umber", roof.transform, (x+endX)/2, -.385f+n*.0001f, (z+endZ)/2,
            delta.magnitude,.0001f,.0028f, n%2==0 ? "865844" : "805040");
        mark.transform.localRotation = Quaternion.Euler(0,-Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg,0);
        strokes.Add((mark.transform, new Vector3(x,mark.transform.localPosition.y,z), delta.magnitude));
    }

    public void SetPage(bool blue, bool drawn, bool animate)
    {
        sheet.SetActive(blue);
        roof.SetActive(drawn);
        progress = drawn && animate ? 0 : strokes.Count;
        UpdateStrokes();
    }

    public void FinishDrawing()
    {
        progress = strokes.Count;
        UpdateStrokes();
    }

    void Update()
    {
        if (!Drawing || progress >= strokes.Count) return;
        progress = Mathf.MoveTowards(progress, strokes.Count, Time.deltaTime * 10f);
        UpdateStrokes();
    }

    void UpdateStrokes()
    {
        for (int i = 0; i < strokes.Count; i++)
        {
            var (mark, start, length) = strokes[i];
            float width = length * Mathf.Clamp01(progress-i);
            mark.gameObject.SetActive(width > 0);
            mark.localScale = new Vector3(width,.0001f,.0028f);
            mark.localPosition = start + mark.localRotation * Vector3.right * (width*.5f);
        }
    }

    GameObject Box(string label, Transform parent, float x, float y, float z,
        float width, float height, float depth, string hex)
    {
        if (!materials.TryGetValue(hex, out var material))
        {
            material = new Material(Resources.Load<Shader>("Kalpana/Stationery"));
            ColorUtility.TryParseHtmlString("#" + hex, out var colour);
            material.SetColor("_BaseColor", colour);
            materials.Add(hex, material);
        }
        return Part(PrimitiveType.Cube, label, parent, new Vector3(x,y,z), new Vector3(width,height,depth), material);
    }

    static GameObject Part(PrimitiveType type, string label, Transform parent,
        Vector3 point, Vector3 size, Material material)
    {
        var obj = GameObject.CreatePrimitive(type);
        obj.name = label;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = point;
        obj.transform.localScale = size;
        Destroy(obj.GetComponent<Collider>());
        var renderer = obj.GetComponent<Renderer>();
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.sharedMaterial = material;
        return obj;
    }

    void OnDestroy()
    {
        if (room) Destroy(room.gameObject);
        foreach (var material in materials.Values) Destroy(material);
    }
}
