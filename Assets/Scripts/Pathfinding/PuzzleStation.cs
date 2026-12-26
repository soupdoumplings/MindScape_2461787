using UnityEngine;
using UnityEngine.Events;

/// <summary>One interaction per station. A puzzle supplies its own solution logic.</summary>
public sealed class PuzzleStation : MonoBehaviour
{
    public GridPlayerMover player;
    public Vector3Int cell;
    public UnityEvent opened = new();
    public UnityEvent cancelled = new();
    public UnityEvent failed = new();
    public int correctChoice;
    public int Mistakes { get; private set; }
    public UnityEvent solved = new();
    public bool Active { get; private set; }
    public bool Solved { get; private set; }
    public bool Available => isActiveAndEnabled && player != null && !player.IsMoving &&
        player.CurrentCell == cell && !Active && !Solved && !player.PuzzleLocked;

    public bool Begin()
    {
        if (!Available) return false;
        player.PuzzleLocked = true;
        Mistakes = 0;
        Active = true;
        opened.Invoke();
        return true;
    }

    public bool Submit(int choice)
    {
        if (!Active) return false;
        if (choice != correctChoice)
        {
            Mistakes++;
            failed.Invoke();
            return false;
        }
        Finish(true);
        return true;
    }

    public void Cancel() => Finish(false);
    private void OnDisable() => Cancel();

    private void Finish(bool success)
    {
        if (!Active) return;
        Active = false;
        Solved = success;
        if (player != null) player.PuzzleLocked = false;
        (success ? solved : cancelled).Invoke();
    }
}
