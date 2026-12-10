using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>On-screen controls/status for PlayerMovementTest only.</summary>
[RequireComponent(typeof(PlayerMover))]
public sealed class PlayerMovementTestHud : MonoBehaviour
{
    private PlayerMover mover;
    private PlayerMovementStabilityMonitor stabilityMonitor;
    private bool testPaused;

    private void Awake()
    {
        mover = GetComponent<PlayerMover>();
        stabilityMonitor = GetComponent<PlayerMovementStabilityMonitor>();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.f2Key.wasPressedThisFrame)
            mover.SetInputEnabled(!mover.InputEnabled);

        if (Keyboard.current != null && Keyboard.current.f3Key.wasPressedThisFrame)
        {
            testPaused = !testPaused;
            Time.timeScale = testPaused ? 0f : 1f;
        }
    }

    private void OnDisable()
    {
        // A test scene must never leave the application paused after it closes.
        Time.timeScale = 1f;
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(20f, 20f, 410f, 160f), "Player Movement Test");
        GUI.Label(new Rect(38f, 50f, 375f, 20f), "Keyboard: WASD     Controller: left stick or D-pad");
        GUI.Label(new Rect(38f, 72f, 375f, 20f), $"Input: {mover.ActiveInputDevice}   Speed: {mover.PlanarVelocity.magnitude:0.0}");
        GUI.Label(new Rect(38f, 94f, 375f, 20f), $"Controller connected: {(Gamepad.current != null ? "Yes" : "No")}");
        GUI.Label(new Rect(38f, 116f, 375f, 20f), $"Input blocked: {!mover.InputEnabled}   Paused: {testPaused}");
        GUI.Label(new Rect(38f, 138f, 375f, 20f), "F2: input block   F3: pause/resume");
        GUI.Label(new Rect(38f, 160f, 375f, 20f), $"Stability guard: {(stabilityMonitor.IsStable ? "PASS" : "FAILED")}");
    }
}
