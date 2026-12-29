using UnityEngine;

public static class BirthdayProps
{
    public static GameObject CreateChild(Transform root)
    {
        var actor = new GameObject("Pip at home");
        actor.SetActive(false);
        actor.transform.SetParent(root, false);
        actor.transform.localScale = Vector3.one * 1.73f;

        // The UVs point at the centres of these flat swatches.
        var palette = new Texture2D(8, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        int[] colours = { 0x281E30, 0x82412D, 0xF4B88A, 0xD97432, 0x3B506E, 0x228D9A, 0xF9CC55, 0xFFFFFF };
        for (int i = 0; i < colours.Length; i++)
        {
            int rgb = colours[i];
            palette.SetPixel(i, 0, new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255));
        }
        palette.Apply(false, true);
        var paint = MakePaint();
        paint.SetTexture("_BaseMap", palette);

        var gait = actor.AddComponent<WoodlandGait>();
        gait.body = Bone(actor.transform, "Body", Vector3.zero);
        gait.leftLeg = Bone(actor.transform, "LegL", new Vector3(-.08357f, .17625f, -.02875f));
        gait.rightLeg = Bone(actor.transform, "LegR", new Vector3(.08357f, .17625f, -.02875f));
        gait.leftArm = Bone(gait.body, "ArmL", new Vector3(-.143f, .28775f, -.01725f));
        gait.rightArm = Bone(gait.body, "ArmR", new Vector3(.143f, .28775f, -.01725f));
        // WoodlandGait expects a tail socket even on the human rig.
        gait.tail = new GameObject("Unused tail socket").transform;
        gait.tail.SetParent(gait.body, false);
        gait.strideLength = .78f;
        actor.SetActive(true);
        return actor;

        Transform Bone(Transform parent, string key, Vector3 position)
        {
            var bone = AddMesh(parent, "Child" + key, paint, 0xFFFFFF);
            bone.localPosition = position;
            return bone;
        }
    }

    public static void PlaceCandyCake(Transform world)
    {
        var paint = MakePaint();
        var table = new GameObject("Birthday table").transform;
        table.SetParent(world, false);
        table.localPosition = new Vector3(1, 0, 2);
        Disc(.04f, .50f, .04f, 0x653744);
        Disc(.31f, .19f, .27f, 0xF486C5);
        Disc(.59f, .96f, .05f, 0xAD489D);
        Disc(.66f, .91f, .02f, 0xFFF0C6);
        var cake = new GameObject("Birthday cake").transform;
        cake.SetParent(table, false);
        cake.localPosition = Vector3.up * .68f;
        cake.localScale = new Vector3(1, 1.55f, 1);
        AddMesh(cake, "CakeBase", paint, 0xAC72E5);
        AddMesh(cake, "CakeFilling", paint, 0xFFF0D0);
        AddMesh(cake, "CakeIcing", paint, 0xFF8BBF);
        AddMesh(cake, "CakeCandles", paint, 0xFFF3EA);
        AddMesh(cake, "CakeFlames", paint, 0xFFBA2E);

        void Disc(float y, float diameter, float halfHeight, int colour)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            part.transform.SetParent(table, false);
            part.transform.localPosition = Vector3.up * y;
            part.transform.localScale = new Vector3(diameter, halfHeight, diameter);
            Object.Destroy(part.GetComponent<Collider>());
            var renderer = part.GetComponent<Renderer>();
            renderer.sharedMaterial = paint;
            Tint(renderer, colour);
        }
    }

    static Material MakePaint()
    {
        var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.SetFloat("_Smoothness", .18f);
        mat.SetFloat("_Cull", 0f);
        return mat;
    }

    static Transform AddMesh(Transform parent, string name, Material material, int colour)
    {
        var part = new GameObject(name);
        part.transform.SetParent(parent, false);
        part.AddComponent<MeshFilter>().sharedMesh = Resources.Load<Mesh>("BirthdayArt/" + name);
        var renderer = part.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        Tint(renderer, colour);
        return part.transform;
    }

    static void Tint(Renderer renderer, int rgb)
    {
        var properties = new MaterialPropertyBlock();
        properties.SetColor("_BaseColor", new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255));
        renderer.SetPropertyBlock(properties);
    }
}
