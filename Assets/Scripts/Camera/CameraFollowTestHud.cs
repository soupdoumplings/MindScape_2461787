using UnityEngine;

/// <summary>Small control guide for the isolated camera test scene.</summary>
public sealed class CameraFollowTestHud : MonoBehaviour
{
    private void OnGUI()
    {
        GUI.Box(new Rect(20f, 20f, 480f, 114f), "Third-Person Camera Test");
        GUI.Label(new Rect(38f, 50f, 445f, 20f), "Move player: WASD / arrows / controller left stick or D-pad");
        GUI.Label(new Rect(38f, 72f, 445f, 20f), "Orbit camera: hold right mouse and drag, or use controller right stick");
        GUI.Label(new Rect(38f, 94f, 445f, 20f), "The camera follows smoothly behind the player.");
    }
}
