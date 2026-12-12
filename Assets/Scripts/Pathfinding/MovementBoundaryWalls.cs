using UnityEngine;

/// <summary>Creates visible, solid walls and obstacles for the collision test scene.</summary>
public sealed class MovementBoundaryWalls : MonoBehaviour
{
    [SerializeField, Min(1f)] private float halfWidth = 8.5f;
    [SerializeField, Min(1f)] private float halfDepth = 8.5f;
    [SerializeField, Min(0.1f)] private float wallThickness = 0.5f;
    [SerializeField, Min(0.1f)] private float wallHeight = 2.5f;

    private Material wallMaterial;

    private void Awake()
    {
        ApplyMaterialToSceneObject("Boundary Test Floor", new Color(0.11f, 0.15f, 0.21f));
        ApplyMaterialToSceneObject("Boundary Test Player", new Color(0.1f, 0.55f, 0.95f));

        CreateBox("North Boundary", new Vector3(0f, wallHeight * 0.5f, halfDepth), new Vector3(halfWidth * 2f + wallThickness, wallHeight, wallThickness), new Color(0.16f, 0.4f, 0.85f));
        CreateBox("South Boundary", new Vector3(0f, wallHeight * 0.5f, -halfDepth), new Vector3(halfWidth * 2f + wallThickness, wallHeight, wallThickness), new Color(0.16f, 0.4f, 0.85f));
        CreateBox("East Boundary", new Vector3(halfWidth, wallHeight * 0.5f, 0f), new Vector3(wallThickness, wallHeight, halfDepth * 2f + wallThickness), new Color(0.16f, 0.4f, 0.85f));
        CreateBox("West Boundary", new Vector3(-halfWidth, wallHeight * 0.5f, 0f), new Vector3(wallThickness, wallHeight, halfDepth * 2f + wallThickness), new Color(0.16f, 0.4f, 0.85f));

        CreateBox("Centre Obstacle", new Vector3(2f, 0.75f, 1f), new Vector3(2.2f, 1.5f, 1.5f), new Color(0.85f, 0.22f, 0.18f));
        CreateBox("West Obstacle", new Vector3(-3.5f, 0.75f, -2.5f), new Vector3(1.5f, 1.5f, 3.5f), new Color(0.85f, 0.22f, 0.18f));
    }

    private void CreateBox(string objectName, Vector3 position, Vector3 scale, Color color)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = objectName;
        box.transform.SetParent(transform, false);
        box.transform.position = position;
        box.transform.localScale = scale;

        Renderer renderer = box.GetComponent<Renderer>();
        renderer.sharedMaterial = GetWallMaterial();
        MaterialPropertyBlock properties = new MaterialPropertyBlock();
        properties.SetColor("_BaseColor", color);
        properties.SetColor("_Color", color);
        renderer.SetPropertyBlock(properties);
    }

    private void ApplyMaterialToSceneObject(string objectName, Color color)
    {
        GameObject sceneObject = GameObject.Find(objectName);
        Renderer renderer = sceneObject != null ? sceneObject.GetComponent<Renderer>() : null;
        if (renderer == null)
            return;

        renderer.sharedMaterial = GetWallMaterial();
        MaterialPropertyBlock properties = new MaterialPropertyBlock();
        properties.SetColor("_BaseColor", color);
        properties.SetColor("_Color", color);
        renderer.SetPropertyBlock(properties);
    }

    private Material GetWallMaterial()
    {
        if (wallMaterial != null)
            return wallMaterial;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");

        wallMaterial = new Material(shader);
        return wallMaterial;
    }

    private void OnDestroy()
    {
        if (wallMaterial != null)
            Destroy(wallMaterial);
    }
}
