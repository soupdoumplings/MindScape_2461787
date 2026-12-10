using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Manual evidence check for the blocked neighbour in GridMovementTest.</summary>
[RequireComponent(typeof(GridPlayerMover))]
public sealed class GridBlockedCellTest : MonoBehaviour
{
    private GridPlayerMover mover;

    private void Awake() => mover = GetComponent<GridPlayerMover>();

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.f4Key.wasPressedThisFrame || mover.IsMoving)
            return;

        Vector3Int before = mover.CurrentCell;
        bool accepted = mover.TryMove(GridPlayerMover.MoveDirection.Right);
        bool stayedInCell = mover.CurrentCell == before;

        if (!accepted && stayedInCell && mover.LastMoveResult.StartsWith("Blocked"))
            Debug.Log($"[Grid Movement Test] PASS: blocked neighbour rejected; player remains at {before}.");
        else
            Debug.LogError("[Grid Movement Test] FAILED: blocked-cell test must be run from the initial cell (1, 0, 0).");
    }
}
