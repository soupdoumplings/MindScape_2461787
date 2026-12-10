using UnityEngine;

/// <summary>Simple status panel for the isolated grid movement scene.</summary>
[RequireComponent(typeof(GridPlayerMover))]
public sealed class GridMovementTestHud : MonoBehaviour
{
    private GridPlayerMover mover;

    private void Awake() => mover = GetComponent<GridPlayerMover>();

    private void OnGUI()
    {
        GUI.Box(new Rect(20f, 20f, 430f, 158f), "Grid Movement Test");
        GUI.Label(new Rect(38f, 50f, 395f, 20f), "Keyboard: WASD / arrow keys   Controller: left stick or D-pad");
        GUI.Label(new Rect(38f, 72f, 395f, 20f), $"Cell: {mover.CurrentCell}   Moving: {mover.IsMoving}");
        GUI.Label(new Rect(38f, 94f, 395f, 20f), $"Last result: {mover.LastMoveResult}");
        GUI.Label(new Rect(38f, 116f, 395f, 20f), "Try the red cells: they must report Blocked and never be entered.");
        GUI.Label(new Rect(38f, 138f, 395f, 20f), "From the initial cell, press F4 to verify the blocked neighbour.");
        GUI.Label(new Rect(38f, 160f, 395f, 20f), "Press F5 to run repeated moves and verify there is no positional drift.");
    }
}
