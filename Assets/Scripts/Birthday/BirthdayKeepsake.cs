using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// All profiles are in millimetres, with +Z pointing out from the wrist.
public sealed class BirthdayKeepsake : MonoBehaviour
{
    Transform hand, paw;
    Material cloth;
    Texture2D polish;
    readonly List<Mesh> meshes = new();
    float lift;

    readonly struct Section
    {
        public readonly Vector3 centre;
        public readonly float width, height;
        public Section(float x, float y, float z, float w, float h)
        {
            centre = new Vector3(x,y,z);
            width = w;
            height = h;
        }
    }

    void Awake()
    {
        cloth = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        cloth.SetFloat("_Smoothness", .16f);
        hand = Group("Pip's hand");
        paw = Group("Pip's paw");
        BuildHand();
        BuildPaw();
        BuildSleeve();
        polish = PaintStone();
        Sweep(transform,"Creek stone",0xFFFFFF,
            new(-6,27,-14,0,0), new(-6,27,-13,10,3), new(-5,27,-10,18,6),
            new(-4,27,-5,24,9), new(-3,27,1,28,10.5f), new(-2,27,9,30,11),
            new(-1,27,16,29,10), new(0,27,22,25,8), new(1,27,27,19,6),
            new(2,27,31,11,3), new(2,27,32,0,0));
        transform.Find("Creek stone").localScale = new Vector3(.81f,.91f,.86f);
        Pose(false,false,true);
    }

    void BuildHand()
    {
        var palm = Instantiate(Resources.Load<GameObject>("Kalpana/Palm"), hand, false);
        var skin = palm.GetComponentInChildren<MeshRenderer>();
        skin.shadowCastingMode = ShadowCastingMode.Off;
        skin.receiveShadows = false;
        skin.sharedMaterial = cloth;
        var properties = new MaterialPropertyBlock();
        properties.SetTexture("_BaseMap", Resources.Load<Texture2D>("Kalpana/PalmSkin"));
        properties.SetColor("_BaseColor", new Color(1f,.95f,.9f));
        skin.SetPropertyBlock(properties);
    }

    void BuildPaw()
    {
        Sweep(paw,"Fur",0xB35B38,
            new(0,-5,-73,0,0), new(0,-5,-64,25,19), new(0,-6,-33,30,20),
            new(0,-6,-15,39,22), new(0,-5,4,44,23), new(0,-4,23,43,23),
            new(0,-2,33,36,18), new(0,0,42,21,12), new(0,1,45,0,0));
        Sweep(paw,"Pad",0x6A3540,
            new(0,12,-25,0,0), new(0,13,-19,21,7), new(0,14,-9,30,7),
            new(0,14,4,28,7), new(0,15,16,20,6), new(0,16,26,0,0));
        for (int i=0;i<4;i++)
        {
            float x = (i-1.5f)*22f;
            float z = Mathf.Abs(x)>20 ? 27 : 36;
            Sweep(paw,"Toe",0xF9CF9F,
                new(x,-4,z-16,0,0), new(x,-2,z-7,10,13),
                new(x,2,z,12,16), new(x,9,z+10,12,16),
                new(x,19,z+15,11,14), new(x,27,z+16,9,11),
                new(x,32,z+16,6,7), new(x,35,z+16,0,0));
            Sweep(paw,"Bean",0x884749,
                new(x,17,z-6,0,0), new(x,19,z-3,6,4),
                new(x,23,z+1,8,6), new(x,28,z+5,7,5), new(x,32,z+9,0,0));
        }
    }

    void BuildSleeve()
    {
        Sweep(transform,"Sleeve",0x1B626C,
            new(0,-15,-335,0,0), new(0,-15,-314,52,48), new(0,-10,-146,43,40),
            new(0,-9,-116,48,43), new(0,-7,-104,44,39), new(0,-6,-94,46,42),
            new(0,-6,-83,47,43), new(0,-6,-76,42,39), new(0,-6,-70,32,30),
            new(0,-6,-68,0,0));
        Sweep(transform,"Ribbed cuff",0x38958C,
            new(0,-5,-82,0,0), new(0,-5,-79,34,28), new(0,-5,-76,37,31),
            new(0,-5,-54,35,28), new(0,-5,-49,36,29), new(0,-5,-46,34,27),
            new(0,-5,-45,28,22), new(0,-5,-48,22,16), new(0,-5,-51,0,0));
        Sweep(transform,"Trim",0xEFB65F,
            new(0,-5,-68,34,28), new(0,-5,-67,37,31),
            new(0,-5,-62,37,31), new(0,-5,-61,34,28));
    }

    public void Pose(bool fantasy, bool raised, bool instant)
    {
        if (paw.gameObject.activeSelf != fantasy) paw.gameObject.SetActive(fantasy);
        if (hand.gameObject.activeSelf == fantasy) hand.gameObject.SetActive(!fantasy);
        float target = raised ? 1 : 0;
        lift = instant ? target : Mathf.MoveTowards(lift,target,Time.unscaledDeltaTime*1.45f);
        float t = Mathf.SmoothStep(0,1,lift);
        float breath = instant ? 0 : Mathf.Sin(Time.time*2.35f)*.002f;
        transform.localPosition = Vector3.Lerp(new(.185f,-.149f,.425f),new(.068f,-.082f,.377f),t) + Vector3.up*breath;
        transform.localRotation = Quaternion.Euler(-21-5*t,-32+9*t,-7);
    }

    Transform Group(string label)
    {
        var group = new GameObject(label).transform;
        group.SetParent(transform,false);
        return group;
    }


    // Sweep elliptical sections along the bones, transporting the local X axis around each bend.
    void Sweep(Transform root,string label,int rgb,params Section[] rings)
    {
        bool ribbing = label=="Ribbed cuff";
        bool stone = label=="Creek stone";
        int sides = ribbing ? 64 : (stone ? 32 : 16);
        var points = new Vector3[sides*rings.Length];
        var uv = new Vector2[points.Length];
        var triangles = new List<int>();
        Vector3 right = Vector3.right;
        for (int i=0; i<rings.Length; i++)
        {
            Section section = rings[i];
            Vector3 tangent = rings[Mathf.Min(rings.Length-1,i+1)].centre -
                              rings[Mathf.Max(0,i-1)].centre;
            Vector3 up = Vector3.Cross(tangent,right).normalized;
            right = Vector3.Cross(up,tangent).normalized;
            for (int j=0;j<sides;j++)
            {
                float angle = j*2*Mathf.PI/sides;
                float x = Mathf.Cos(angle), y = Mathf.Sin(angle);
                float ridge = ribbing && j%2==0 ? .95f : 1f;
                float cup = label=="Palm" ? x*x*section.width*.17f : 0f;
                Vector3 p = section.centre + right*(x*section.width*ridge)
                            + up*(y*section.height*ridge+cup);
                int index = i*sides+j;
                points[index] = p*.001f;
                uv[index] = stone ? new Vector2(.5f+(p.x+2)/65f,.5f+(p.z-9)/48f)
                                  : new Vector2((x+1)*.5f, i/(rings.Length-1f));
                if (i==0) continue;
                int next = i*sides+(j+1)%sides;
                if (rings[i-1].width>0)
                {
                    triangles.Add(index-sides); triangles.Add(next-sides); triangles.Add(index);
                }
                if (section.width>0)
                {
                    triangles.Add(index); triangles.Add(next-sides); triangles.Add(next);
                }
            }
        }

        var mesh = new Mesh { name=label, vertices=points, uv=uv, triangles=triangles.ToArray() };
        mesh.RecalculateNormals();
        meshes.Add(mesh);
        var obj = new GameObject(label);
        obj.transform.SetParent(root,false);
        obj.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = obj.AddComponent<MeshRenderer>();
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
        r.sharedMaterial = cloth;
        var tint = new MaterialPropertyBlock();
        tint.SetColor("_BaseColor",new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255));
        if (stone) tint.SetTexture("_BaseMap", polish);
        r.SetPropertyBlock(tint);
    }

    // Paint the sky reflection into the actual pebble surface.
    static Texture2D PaintStone()
    {
        const int size = 128;
        var map = new Texture2D(size,size,TextureFormat.RGBA32,true);
        map.name = "Reflected sky";
        map.wrapMode = TextureWrapMode.Clamp;
        var colors = new Color[size*size];
        for (int j=0;j<size;j++)
        for (int i=0;i<size;i++)
        {
            float x = i/(size-1f), y = j/(size-1f);
            float grain = Mathf.PerlinNoise(x*12,y*24+x*6)-.5f;
            float light = y + grain*.09f - .8f*(x-.42f)*(x-.42f);
            Color baseBlue = Color.Lerp(new Color32(23,54,117,255), new Color32(57,185,224,255),light);
            float band = Mathf.Abs(y-.4f+.15f*x+.045f*Mathf.Sin(x*6)+grain*.04f);
            baseBlue = Color.Lerp(baseBlue,new Color32(132,223,222,255),.38f*Mathf.Clamp01(1-band*21));
            float dx=(x-.34f)*5;
            float dy=(y-.68f-.11f*dx+.09f*dx*dx)*12;
            float shine = Mathf.Clamp01((1-dx*dx-dy*dy)*2);
            float glint = Mathf.Clamp01(2-1000*((x-.21f)*(x-.21f)+(y-.47f)*(y-.47f)));
            colors[j*size+i] = Color.Lerp(baseBlue,new Color32(241,252,235,255),.78f*shine+glint);
        }
        map.SetPixels(colors);
        map.Apply(true,true);
        return map;
    }

    void OnDestroy()
    {
        foreach (Mesh mesh in meshes) Destroy(mesh);
        Destroy(polish);
        Destroy(cloth);
    }
}
