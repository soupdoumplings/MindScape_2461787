using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class BirthdayShore : MonoBehaviour
{
    readonly Dictionary<string,Material> surfaces = new();
    Transform boat;

    public void Dress(Transform bank)
    {
        Prop("Maple", new Vector3(7.46f,-.2f,6.34f), 16, .39f);
        Prop("Maple", new Vector3(-1.62f,-.1f,4.96f), 187, .34f);
        Prop("Lantern", new Vector3(1.26f,0,6.16f), 183, .107f);
        Prop("Lantern", new Vector3(6.3f,0,2.31f), 13, .096f);
        boat = Prop("Riverboat", new Vector3(4.75f,.04f,8.56f), 63, .74f);
        foreach (Vector3 spot in new [] { new Vector3(.12f,0,3.46f), new Vector3(6.29f,0,5.96f),
            new Vector3(1.44f,0,4.05f), new Vector3(4.22f,0,4.05f), new Vector3(-.48f,0,.4f) })
        {
            Prop("Fern", spot, spot.z*75, .42f);
            Prop("Bells", spot, spot.x*82, .234f);
        }
        var flame = new GameObject("Lantern glow").AddComponent<Light>();
        flame.transform.SetParent(bank,false);
        flame.transform.position = new Vector3(2.32f,1.78f,5.72f);
        flame.type = LightType.Point;
        flame.range = 3.38f;
        flame.intensity = 1.34f;
        flame.color = new Color(1f,.56f,.114f);

        Transform Prop(string id, Vector3 feet, float yaw, float scale)
        {
            var model = Instantiate(Resources.Load<GameObject>("Kalpana/"+id),bank,false);
            var t = model.transform;
            t.localPosition = feet;
            t.Rotate(0,yaw,0,Space.World);
            t.localScale *= scale;
            foreach (var part in model.GetComponentsInChildren<MeshRenderer>())
            {
                var slots = part.sharedMaterials;
                for (int i=0;i<slots.Length;i++)
                    slots[i] = Paint(slots[i].name);
                part.sharedMaterials = slots;
            }
            return t;
        }
    }

    Material Paint(string id)
    {
        if (surfaces.TryGetValue(id,out var found)) return found;
        Material m = new Material(Shader.Find("Universal Render Pipeline/Lit")) {name=id};
        surfaces.Add(id,m);
        m.SetFloat("_Smoothness",.16f);
        m.SetFloat("_Cull",(float)CullMode.Off);
        if (id.StartsWith("Riverboat_"))
        {
            m.SetColor("_BaseColor",id.Substring(10) switch {
                "Brass" or "Inlay" or "Rim" => new Color(.96f,.57f,.16f),
                "Wash" => new Color(.06f,.52f,.54f),
                "Indigo" => new Color(.11f,.13f,.28f),
                _ => new Color(.53f,.25f,.17f)
            });
        }
        else
        {
            var tex = Resources.Load<Texture2D>("Kalpana/"+(id=="Fern_Leaves"?"Bells_Leaves":id));
            m.SetTexture("_BaseMap",tex);
            if (id.Contains("Leaves") || id.Contains("Flowers"))
            {
                m.EnableKeyword("_ALPHATEST_ON");
                m.SetFloat("_AlphaClip",1);
                m.SetFloat("_Cutoff",.25f);
                m.renderQueue = (int)RenderQueue.AlphaTest;
            }
            if (id.StartsWith("Lantern_"))
            {
                m.EnableKeyword("_EMISSION");
                m.SetTexture("_EmissionMap",tex);
                m.SetColor("_EmissionColor",new Color(.82f,.51f,.14f));
            }
        }
        return m;
    }

    void Update()
    {
        if (!boat || !boat.gameObject.activeInHierarchy) return;
        var p=boat.localPosition;
        p.y=.04f+Mathf.Sin(Time.time*1.32f)*.038f;
        boat.localPosition=p;
    }

    void OnDestroy()
    {
        foreach (var m in surfaces.Values) Destroy(m);
    }
}

