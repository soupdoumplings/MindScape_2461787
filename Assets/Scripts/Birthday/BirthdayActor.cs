using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// A shared grid actor carries one human and one guide. Only the human owns ink.
[DefaultExecutionOrder(150)]
public sealed class BirthdayActor : MonoBehaviour
{
    readonly Dictionary<string, Material> materials = new();
    readonly Dictionary<string, Transform> joints = new();
    readonly Dictionary<string, Quaternion> rest = new();
    Camera eye;
    Transform ink;
    Vector3 previous;
    float phase, moving;
    bool guide;

    public static GameObject Create(Transform parent, Camera view, bool magical)
    {
        var actor = new GameObject(magical ? "Ember" : "Mum");
        actor.transform.SetParent(parent, false);
        var motion = actor.AddComponent<BirthdayActor>();
        motion.guide = magical;
        motion.eye = view;
        var model = Instantiate(Resources.Load<GameObject>(magical ? "Kalpana/Guide" : "Kalpana/Mum"),
            actor.transform, false);
        foreach (var bone in model.GetComponentsInChildren<Transform>(true))
        {
            motion.joints[bone.name] = bone;
            motion.rest[bone.name] = bone.localRotation;
        }
        foreach (var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            var slots = skin.sharedMaterials;
            for (int i = 0; i < slots.Length; i++)
                slots[i] = motion.Surface(slots[i].name);
            skin.sharedMaterials = slots;
            skin.updateWhenOffscreen = true;
        }
        // The source skeleton faces Blender -Y. Resolve the imported forward axis from the shoulders.
        var right = motion.joints["ArmR"].position - motion.joints["ArmL"].position;
        if (Vector3.Dot(right, actor.transform.right) < 0)
            model.transform.Rotate(0, 180, 0, Space.Self);
        if (!magical) motion.AddInk();
        return actor;
    }

    Material Surface(string key)
    {
        if (!guide) key = "Silhouette";
        if (materials.TryGetValue(key, out var cached)) return cached;
        if (!guide)
        {
            var silhouette = new Material(Resources.Load<Shader>("Kalpana/Silhouette"));
            materials.Add(key, silhouette);
            return silhouette;
        }
        var surface = new Material(Shader.Find("Universal Render Pipeline/Lit")) {name = key};
        materials.Add(key, surface);
        var tint = key switch
        {
            "Pants" => 0x28223F, "Cloak" => 0xF5A12D, "Shirt" => 0x16616A,
            "ShirtBonds" => 0xFFCE6C, "Belt" => 0x7D452C, "Boots" => 0x492F31,
            "Night" => 0x21274A, "Glass" => 0x28DDFF, "Amber" => 0xFFC353,
            "Walnut" => 0x552E25, _ => 0xFFFFFF
        };
        surface.SetColor("_BaseColor", new Color32((byte)(tint>>16),(byte)(tint>>8),(byte)tint,255));
        if (key == "Copper")
            surface.SetTexture("_BaseMap", Resources.Load<Texture2D>("Kalpana/" + key));
        surface.SetFloat("_Smoothness", key == "Buttons" || key == "Amber" ? .63f : .18f);
        surface.SetFloat("_Cull", (float)CullMode.Off);
        return surface;
    }

    void AddInk()
    {
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "Unseen";
        Destroy(quad.GetComponent<Collider>());
        ink = quad.transform;
        ink.SetParent(transform, false);
        ink.localScale = new Vector3(.286f,.307f,1);
        var renderer = quad.GetComponent<Renderer>();
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        var paint = new Material(Resources.Load<Shader>("Kalpana/FaceInk"));
        materials.Add("FaceInk", paint);
        renderer.sharedMaterial = paint;
    }

    void OnEnable() { previous = transform.position; moving = phase = 0; }

    void Swing(string key, float angle, Vector3 axis)
    {
        var bone = joints[key];
        var localAxis = bone.parent.InverseTransformDirection(transform.TransformDirection(axis));
        bone.localRotation = Quaternion.AngleAxis(angle,localAxis) * rest[key];
    }

    void LateUpdate()
    {
        float distance = Vector3.Distance(previous, transform.position);
        previous = transform.position;
        moving = Mathf.MoveTowards(moving, distance > .0001f ? 1 : 0, 10 * Time.deltaTime);
        phase += distance * (2 * Mathf.PI / 1.41f);
        float step = moving * Mathf.Sin(phase);
        float breath = Mathf.Sin(Time.time * 1.9f);
        Swing("ThighL", 24*step, Vector3.right);
        Swing("ThighR", -24*step, Vector3.right);
        Swing("ShinL", Mathf.Max(0,step)*26, Vector3.right);
        Swing("ShinR", Mathf.Max(0,-step)*26, Vector3.right);
        Swing("ArmL", -12*step + breath*1.7f, Vector3.right);
        Swing("ArmR", 12*step - breath*2.3f, Vector3.right);
        Swing("Chest", breath*.95f, Vector3.right);
        Swing("Head", breath*1.5f, Vector3.forward);
        if (guide)
        {
            Swing("Tail2", 12*Mathf.Sin(Time.time*2.3f), Vector3.up);
            Swing("EarL", 8*Mathf.Pow(Mathf.Max(0,Mathf.Sin(Time.time*2.4f)),12), Vector3.forward);
            return;
        }
        var centre = joints["Head"].position + transform.up*.074f + transform.forward*.038f;
        var towardsEye = (eye.transform.position - centre).normalized;
        ink.gameObject.SetActive(Vector3.Dot(towardsEye, transform.forward) > -.28f);
        ink.SetPositionAndRotation(centre + towardsEye*.107f,
            Quaternion.LookRotation(-towardsEye, joints["Head"].up));
    }

    void OnDestroy()
    {
        foreach (var surface in materials.Values) Destroy(surface);
    }
}

