using UnityEngine;
using UnityEngine.Rendering;

public sealed class BirthdayStage : MonoBehaviour
{
    Transform reality, fantasy;
    Camera view;
    GameObject bridgeGate, marker;
    Transform[] lamps;
    Material matte, glow;
    Mesh jewel;
    Light key, candle;
    Material room, depthOnly;
    AudioClip taps;
    static readonly Color Amber = new Color(1,0.63f,0.17f);

    public void Build(Camera sceneView, Vector3Int[] lights, Vector3Int home)
    {
        view = sceneView;
        reality = new GameObject("Saturday morning").transform;
        fantasy = new GameObject("Candy Area").transform;
        // Pip can look around but stays at the table while in reality.
        var roomShell = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        roomShell.name = "Kitchen panorama";
        Destroy(roomShell.GetComponent<Collider>());
        roomShell.transform.SetParent(reality, false);
        roomShell.transform.position = new Vector3(3,1.1f,1);
        roomShell.transform.localScale = Vector3.one * 50;
        room = new Material(Resources.Load<Shader>("Kalpana/KitchenView"));
        room.SetTexture("_Day", Resources.Load<Texture2D>("Kalpana/Kitchen"));
        room.SetTexture("_Dusk", Resources.Load<Texture2D>("Kalpana/Dusk"));
        var shell = roomShell.GetComponent<Renderer>();
        shell.shadowCastingMode = ShadowCastingMode.Off;
        shell.sharedMaterial = room;
        BirthdayTerrain.BuildGarden(fantasy);
        gameObject.AddComponent<BirthdayShore>().Dress(fantasy);
        // Write the table depth so feet behind the photographed cloth stay hidden.
        var table = GameObject.CreatePrimitive(PrimitiveType.Cube);
        table.name = "Table occlusion";
        table.transform.SetParent(reality,false);
        table.transform.position = new Vector3(2.17f,.419f,2.56f);
        table.transform.localScale = new Vector3(2.03f,.766f,1.05f);
        Destroy(table.GetComponent<Collider>());
        var depth = table.GetComponent<Renderer>();
        depth.shadowCastingMode = ShadowCastingMode.Off;
        depth.sharedMaterial = depthOnly = new Material(Resources.Load<Shader>("Kalpana/DepthOnly"));

        BirthdayProps.PlaceCandyCake(fantasy);

        key = new GameObject("Window light").AddComponent<Light>();
        key.type = LightType.Directional;
        key.transform.rotation = Quaternion.Euler(48,-35,0);
        key.shadows = LightShadows.Soft;
        key.shadowStrength = .58f;
        candle = new GameObject("Candle glow").AddComponent<Light>();
        candle.type = LightType.Point;
        candle.transform.position = new Vector3(2.15f,1.22f,2.25f);
        candle.color = new Color(1f,.58f,.23f);
        candle.range = 4.1f;
        candle.intensity = 2.1f;
        RenderSettings.sun = key;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.77f,.76f,.85f);
        matte = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        matte.SetFloat("_Smoothness",.14f);
        glow = new Material(matte);
        glow.EnableKeyword("_EMISSION");
        glow.SetColor("_EmissionColor", Amber * 1.4f);
        Gate(fantasy,3,new Color(.85f,.35f,.52f));
        bridgeGate = Gate(fantasy,5,new Color(.51f,.31f,.67f));

        lamps = new Transform[lights.Length + 1];
        for (int i = 0; i < lamps.Length; i++)
        {
            var lamp = new GameObject(i == lights.Length ? "Home" : "Landing light " + (i+1)).transform;
            lamp.SetParent(fantasy,false);
            lamp.position = i == lights.Length ? home : lights[i];
            lamps[i] = lamp;
            lamp.gameObject.SetActive(false);
            Part(lamp,"Brass rim",PrimitiveType.Cylinder,Vector3.up*.022f,new Vector3(.6f,.022f,.6f),Amber);
            Part(lamp,"Lens",PrimitiveType.Cylinder,Vector3.up*.052f,new Vector3(.49f,.012f,.49f),Color.white,true);
        }
        marker = new GameObject("Your next light");
        marker.transform.SetParent(fantasy,false);
        jewel = new Mesh {
            name = "Lantern crystal",
            vertices = new[] { Vector3.up*.19f, Vector3.down*.19f, Vector3.left*.095f,
                Vector3.forward*.095f, Vector3.right*.095f, Vector3.back*.095f },
            triangles = new[] {0,2,3, 0,3,4, 0,4,5, 0,5,2, 1,3,2, 1,4,3, 1,5,4, 1,2,5}
        };
        jewel.RecalculateNormals();
        marker.AddComponent<MeshFilter>().sharedMesh = jewel;
        var crystal = marker.AddComponent<MeshRenderer>();
        crystal.sharedMaterial = glow;
        var colour = new MaterialPropertyBlock();
        colour.SetColor("_BaseColor",Amber);
        crystal.SetPropertyBlock(colour);
        var pool = marker.AddComponent<Light>();
        pool.type = LightType.Point;
        pool.color = Amber;
        pool.range = 1.55f;
        pool.intensity = .65f;
        marker.SetActive(false);
    }

    GameObject Gate(Transform world, int x, Color colour)
    {
        var gift = new GameObject("Wrapped gate");
        gift.transform.SetParent(world,false);
        gift.transform.position = new Vector3(x,.32f,4);
        Part(gift.transform,"Paper",PrimitiveType.Cube, Vector3.zero,new Vector3(.88f,.64f,.8f),colour);
        Part(gift.transform,"Ribbon",PrimitiveType.Cube, Vector3.zero,new Vector3(.14f,.66f,.82f),Amber);
        Part(gift.transform,"Lid",PrimitiveType.Cube, Vector3.up*.24f,new Vector3(.91f,.085f,.84f),Amber);
        return gift;
    }

    GameObject Part(Transform root,string label,PrimitiveType type,Vector3 position,Vector3 size,Color tint,bool lit=false)
    {
        var obj = GameObject.CreatePrimitive(type);
        obj.name = label;
        obj.transform.SetParent(root,false);
        obj.transform.localPosition = position;
        obj.transform.localScale = size;
        Destroy(obj.GetComponent<Collider>());
        var mesh = obj.GetComponent<Renderer>();
        mesh.sharedMaterial = lit ? glow : matte;
        var properties = new MaterialPropertyBlock();
        properties.SetColor("_BaseColor",tint);
        mesh.SetPropertyBlock(properties);
        return obj;
    }

    public void MarkTrail(int index)
    {
        var target = lamps[index];
        target.gameObject.SetActive(true);
        marker.transform.position = target.position + Vector3.up*.57f;
        marker.SetActive(true);
    }

    public void FinishTrail()
    {
        marker.SetActive(false);
        bridgeGate.SetActive(false);
    }

    // Two short, damped wooden knocks. The dialogue also captions this cue.
    public void Knock()
    {
        const int rate = 24000;
        float[] samples = new float[rate/2];
        for (int i=0; i<rate/6; i++)
        {
            float t = i/(float)rate;
            float hit = Mathf.Min(1,t*1000) * Mathf.Exp(-40*t) *
                (.46f*Mathf.Sin(2*Mathf.PI*308*t)+.24f*Mathf.Sin(2*Mathf.PI*715*t));
            samples[i] = hit;
            samples[i+rate/4] = .78f*hit;
        }
        taps = AudioClip.Create("Room for one more",samples.Length,1,rate,false);
        taps.SetData(samples,0);
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.PlayOneShot(taps,.55f);
    }

    public void ShowWorld(bool magical)
    {
        reality.gameObject.SetActive(!magical);
        fantasy.gameObject.SetActive(magical);
        key.color = magical ? new Color(.98f,.89f,1) : new Color(1,.92f,.8f);
        key.intensity = magical ? .98f : 1.18f;
        RenderSettings.ambientLight = magical ? new Color(.58f,.59f,.82f) : new Color(.42f,.46f,.53f);
        candle.enabled = false;
        room.SetFloat("_Night", 0);
        view.backgroundColor = magical ? new Color(.31f,.68f,.84f) : new Color(.17f,.23f,.26f);
        RenderSettings.fog = magical;
        RenderSettings.fogColor = view.backgroundColor;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 4;
        RenderSettings.fogEndDistance = 21;
    }

    public void DimLights(bool instant)
    {
        candle.enabled = true;
        if (instant) { key.intensity = .32f; room.SetFloat("_Night", 1); return; }
        StartCoroutine(Dim());
    }

    System.Collections.IEnumerator Dim()
    {
        while (candle.enabled && key.intensity > .32f)
        {
            key.intensity = Mathf.MoveTowards(key.intensity,.32f,Time.unscaledDeltaTime*1.6f);
            room.SetFloat("_Night", Mathf.InverseLerp(1.18f,.32f,key.intensity));
            yield return null;
        }
    }

    void OnDestroy()
    {
        Destroy(depthOnly);
        Destroy(room);
        Destroy(matte);
        Destroy(glow);
        Destroy(jewel);
        if (taps) Destroy(taps);
    }
}
