using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Moves a player exactly one walkable Grid3D cell at a time.</summary>
public sealed class GridPlayerMover : MonoBehaviour
{
    public enum MoveDirection { Up, Down, Left, Right }

    [SerializeField] private Grid3D grid;
    [SerializeField] private Vector3Int initialCell = Vector3Int.zero;
    [SerializeField, Min(0.01f)] private float secondsPerCell = 0.16f;
    [SerializeField, Range(0.1f, 0.95f)] private float controllerThreshold = 0.65f;

    public bool PuzzleLocked { get; internal set; }
    private bool controllerStickHeld;
    private Vector3 targetWorldPosition;
    private bool acceptsPlayerInput = true;

    public Vector3Int CurrentCell { get; private set; }
    public bool IsMoving { get; private set; }
    public Vector3 CurrentCellWorldPosition => GetCellPosition(CurrentCell);
    public string LastMoveResult { get; private set; } = "Ready";

    private void Awake()
    {
        if (grid == null)
            grid = FindAnyObjectByType<Grid3D>();
    }

    private void Start()
    {
        if (grid == null || !grid.IsWalkable(initialCell))
        {
            enabled = false;
            Debug.LogError("GridPlayerMover requires a walkable initial cell and a Grid3D.");
            return;
        }

        CurrentCell = initialCell;
        targetWorldPosition = GetCellPosition(CurrentCell);
        transform.position = targetWorldPosition;
    }

    private void Update()
    {
        if (PuzzleLocked || IsMoving || Time.timeScale <= 0f || !acceptsPlayerInput)
            return;

        if (TryReadKeyboardDirection(out MoveDirection keyboardDirection))
            TryMove(keyboardDirection);
        else if (TryReadControllerDirection(out MoveDirection controllerDirection))
            TryMove(controllerDirection);
    }

    private bool CanEnter(Vector3Int destination)
    {
        return grid.IsWalkable(CurrentCell) && grid.IsWalkable(destination) &&
            grid.GetNeighbours(CurrentCell).Contains(grid.GetNode(destination));
    }

    public bool TryMove(MoveDirection direction)
    {
        if (PuzzleLocked || IsMoving || grid == null)
            return false;

        Vector3Int destination = CurrentCell + ToCellOffset(direction);
        if (!CanEnter(destination))
        {
            LastMoveResult = $"Blocked: {destination}";
            return false;
        }

        StartCoroutine(MoveToCell(destination));
        return true;
    }

    /// <summary>Temporarily reserves movement for an automated test or scripted sequence.</summary>
    public void SetPlayerInputEnabled(bool enabled)
    {
        acceptsPlayerInput = enabled;
        if (enabled)
            controllerStickHeld = false;
    }

    private IEnumerator MoveToCell(Vector3Int destination)
    {
        IsMoving = true;
        Vector3 start = transform.position;
        targetWorldPosition = GetCellPosition(destination);
        float elapsed = 0f;

        while (elapsed < secondsPerCell)
        {
            if (!CanEnter(destination))
            {
                transform.position = targetWorldPosition = start;
                LastMoveResult = "Passage closed";
                IsMoving = false;
                yield break;
            }
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(start, targetWorldPosition, Mathf.Clamp01(elapsed / secondsPerCell));
            if (elapsed < secondsPerCell) yield return null;
        }

        // Snap to the grid coordinate at the end of every move, preventing drift.
        transform.position = targetWorldPosition;
        CurrentCell = destination;
        LastMoveResult = $"Moved to {CurrentCell}";
        IsMoving = false;
    }

    private Vector3 GetCellPosition(Vector3Int cell)
    {
        Vector3 cellPosition = grid.GetCellWorldPosition(cell);
        return new Vector3(cellPosition.x, transform.position.y, cellPosition.z);
    }

    private static Vector3Int ToCellOffset(MoveDirection direction)
    {
        return direction switch
        {
            MoveDirection.Up => new Vector3Int(0, 0, 1),
            MoveDirection.Down => new Vector3Int(0, 0, -1),
            MoveDirection.Left => new Vector3Int(-1, 0, 0),
            _ => new Vector3Int(1, 0, 0)
        };
    }

    private static bool TryReadKeyboardDirection(out MoveDirection direction)
    {
        direction = default;
        if (Keyboard.current == null)
            return false;

        if (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame) { direction = MoveDirection.Up; return true; }
        if (Keyboard.current.sKey.wasPressedThisFrame || Keyboard.current.downArrowKey.wasPressedThisFrame) { direction = MoveDirection.Down; return true; }
        if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame) { direction = MoveDirection.Left; return true; }
        if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame) { direction = MoveDirection.Right; return true; }
        return false;
    }

    private bool TryReadControllerDirection(out MoveDirection direction)
    {
        direction = default;
        if (Gamepad.current == null)
            return false;

        Vector2 stick = Gamepad.current.leftStick.ReadValue();
        Vector2 dpad = Gamepad.current.dpad.ReadValue();
        Vector2 input = dpad.sqrMagnitude > 0.01f ? dpad : stick;
        if (input.magnitude < controllerThreshold)
        {
            controllerStickHeld = false;
            return false;
        }

        if (controllerStickHeld)
            return false;

        controllerStickHeld = true;
        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            direction = input.x < 0f ? MoveDirection.Left : MoveDirection.Right;
        else
            direction = input.y < 0f ? MoveDirection.Down : MoveDirection.Up;
        return true;
    }
}
