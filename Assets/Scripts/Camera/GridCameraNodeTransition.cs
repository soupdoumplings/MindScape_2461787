using UnityEngine;

/// <summary>Switches to first-person while the grid player occupies one chosen story/inspection cell.</summary>
public sealed class GridCameraNodeTransition : MonoBehaviour
{
    [SerializeField] private GridPlayerMover player;
    [SerializeField] private ThirdPersonCamera playerCamera;
    [SerializeField] private Vector3Int firstPersonCell = new Vector3Int(6, 0, 6);

    private Vector3Int previousCell = new Vector3Int(int.MinValue, int.MinValue, int.MinValue);

    private void Awake()
    {
        if (player == null)
            player = FindAnyObjectByType<GridPlayerMover>();
        if (playerCamera == null)
            playerCamera = FindAnyObjectByType<ThirdPersonCamera>();
    }

    private void Update()
    {
        if (player == null || playerCamera == null || player.CurrentCell == previousCell)
            return;

        previousCell = player.CurrentCell;
        bool enterFirstPerson = previousCell == firstPersonCell;
        playerCamera.SetFirstPerson(enterFirstPerson);
        Debug.Log(enterFirstPerson
            ? $"Camera transition: entered {firstPersonCell}; switching to first person."
            : "Camera transition: using third-person follow view.");
    }
}
