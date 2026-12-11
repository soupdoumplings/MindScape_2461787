using UnityEngine;

/// <summary>Small control guide for the isolated camera test scene.</summary>
public sealed class CameraFollowTestHud : MonoBehaviour
{
    private void OnGUI()
    {
        GUI.Box(new Rect(20f, 20f, 520f, 136f), "Third-Person Camera Test");
        GUI.Label(new Rect(38f, 50f, 445f, 20f), "Move player: WASD / arrows / controller left stick or D-pad");
        GUI.Label(new Rect(38f, 72f, 445f, 20f), "Orbit camera: hold right mouse and drag, or use controller right stick");
        GUI.Label(new Rect(38f, 94f, 445f, 20f), "The camera follows smoothly behind the player.");
        GUI.Label(new Rect(38f, 116f, 485f, 20f), "Reach cell (6, 0, 6), marked by a pillar, to zoom into first person.");
    }
}
