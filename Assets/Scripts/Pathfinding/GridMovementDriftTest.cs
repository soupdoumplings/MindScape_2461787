using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Runs repeat grid moves and verifies the player finishes exactly at its starting cell.</summary>
[RequireComponent(typeof(GridPlayerMover))]
public sealed class GridMovementDriftTest : MonoBehaviour
{
    [SerializeField, Min(1)] private int roundTrips = 10;

    private GridPlayerMover mover;
    private bool running;

    private void Awake() => mover = GetComponent<GridPlayerMover>();

    private void Update()
    {
        if (!running && Keyboard.current != null && Keyboard.current.f5Key.wasPressedThisFrame)
            StartCoroutine(RunDriftTest());
    }

    private IEnumerator RunDriftTest()
    {
        Vector3Int startingCell = mover.CurrentCell;
        running = true;
        mover.SetPlayerInputEnabled(false);

        if (mover.IsMoving || !mover.TryMove(GridPlayerMover.MoveDirection.Left))
        {
            Debug.LogWarning("[Grid Movement Test] Drift check needs a walkable cell directly to the left.");
            running = false;
            mover.SetPlayerInputEnabled(true);
            yield break;
        }

        yield return WaitForMoveToFinish();

        for (int trip = 0; trip < roundTrips; trip++)
        {
            if (!mover.TryMove(GridPlayerMover.MoveDirection.Right))
            {
                ReportFailure("could not move right", startingCell);
                yield break;
            }

            yield return WaitForMoveToFinish();

            if (trip == roundTrips - 1)
                break;

            if (!mover.TryMove(GridPlayerMover.MoveDirection.Left))
            {
                ReportFailure("could not move left", startingCell);
                yield break;
            }

            yield return WaitForMoveToFinish();
        }

        float drift = Vector3.Distance(transform.position, mover.CurrentCellWorldPosition);
        if (mover.CurrentCell == startingCell && drift <= 0.0001f)
            Debug.Log($"[Grid Movement Test] PASS: {roundTrips * 2} repeated moves ended at {startingCell} with zero positional drift.");
        else
            Debug.LogError($"[Grid Movement Test] FAILED: ended at {mover.CurrentCell}; positional drift was {drift:F6}.");

        running = false;
        mover.SetPlayerInputEnabled(true);
    }

    private IEnumerator WaitForMoveToFinish()
    {
        while (mover.IsMoving)
            yield return null;
    }

    private void ReportFailure(string reason, Vector3Int expectedCell)
    {
        Debug.LogError($"[Grid Movement Test] FAILED: drift check {reason}; expected to finish at {expectedCell}.");
        running = false;
        mover.SetPlayerInputEnabled(true);
    }
}
