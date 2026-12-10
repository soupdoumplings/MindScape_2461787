using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>On-screen controls/status for PlayerMovementTest only.</summary>
[RequireComponent(typeof(PlayerMover))]
public sealed class PlayerMovementTestHud : MonoBehaviour
{
    private PlayerMover mover;

    private void Awake()
    {
        mover = GetComponent<PlayerMover>();
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(20f, 20f, 410f, 116f), "Player Movement Test");
        GUI.Label(new Rect(38f, 50f, 375f, 20f), "Keyboard: WASD     Controller: left stick or D-pad");
        GUI.Label(new Rect(38f, 72f, 375f, 20f), $"Input: {mover.ActiveInputDevice}   Speed: {mover.PlanarVelocity.magnitude:0.0}");
        GUI.Label(new Rect(38f, 94f, 375f, 20f), $"Controller connected: {(Gamepad.current != null ? "Yes" : "No")}");
        GUI.Label(new Rect(38f, 116f, 375f, 20f), "F2: input block   F3: pause/resume");
    }
}
