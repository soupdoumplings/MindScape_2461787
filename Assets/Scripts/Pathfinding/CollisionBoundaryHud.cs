using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Control/status panel for the isolated collision and boundary scene.</summary>
[RequireComponent(typeof(PlayerMover))]
public sealed class CollisionBoundaryHud : MonoBehaviour
{
    private PlayerMover mover;

    private void Awake() => mover = GetComponent<PlayerMover>();

    private void OnGUI()
    {
        GUI.Box(new Rect(20f, 20f, 460f, 114f), "Collision and Boundary Test");
        GUI.Label(new Rect(38f, 50f, 425f, 20f), "Move: WASD / controller left stick or D-pad");
        GUI.Label(new Rect(38f, 72f, 425f, 20f), $"Input: {mover.ActiveInputDevice}   Speed: {mover.PlanarVelocity.magnitude:0.0}");
        GUI.Label(new Rect(38f, 94f, 425f, 20f), $"Controller connected: {(Gamepad.current != null ? "Yes" : "No")}");
        GUI.Label(new Rect(38f, 116f, 425f, 20f), "Blue walls and red obstacles are solid: the player cannot pass through them.");
    }
}
