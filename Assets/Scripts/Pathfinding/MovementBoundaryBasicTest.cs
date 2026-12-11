using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Provides visible evidence that the collision scene is ready and detects any boundary escape.</summary>
[RequireComponent(typeof(PlayerMover), typeof(Rigidbody), typeof(Collider))]
public sealed class MovementBoundaryBasicTest : MonoBehaviour
{
    [SerializeField, Min(1f)] private float permittedPositionExtent = 8.1f;

    private PlayerMover mover;
    private Rigidbody playerBody;
    private Collider playerCollider;
    private bool reportedBoundaryEscape;

    public bool IsInsideBoundaries { get; private set; } = true;
    public bool BasicTestPassed { get; private set; }
    public int CollisionCount { get; private set; }

    private void Awake()
    {
        mover = GetComponent<PlayerMover>();
        playerBody = GetComponent<Rigidbody>();
        playerCollider = GetComponent<Collider>();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.f4Key.wasPressedThisFrame)
            RunBasicReadinessCheck();
    }

    private void FixedUpdate()
    {
        Vector3 position = transform.position;
        IsInsideBoundaries = Mathf.Abs(position.x) <= permittedPositionExtent && Mathf.Abs(position.z) <= permittedPositionExtent;
        if (!IsInsideBoundaries && !reportedBoundaryEscape)
        {
            reportedBoundaryEscape = true;
            BasicTestPassed = false;
            Debug.LogError($"[Boundary Test] FAILED: player escaped the test boundary at {position}.");
        }
    }

    private void OnCollisionEnter(Collision _)
    {
        CollisionCount++;
    }

    private void RunBasicReadinessCheck()
    {
        MovementBoundaryWalls boundaries = FindAnyObjectByType<MovementBoundaryWalls>();
        int solidColliderCount = boundaries == null ? 0 : boundaries.GetComponentsInChildren<Collider>().Length;
        bool ready = mover.InputEnabled && playerBody != null && !playerBody.isKinematic && playerCollider.enabled && solidColliderCount >= 6 && IsInsideBoundaries;
        BasicTestPassed = ready;

        if (ready)
            Debug.Log($"[Boundary Test] PASS: controls active, player collider/Rigidbody active, {solidColliderCount} solid boundaries/obstacles ready, position is valid.");
        else
            Debug.LogError("[Boundary Test] FAILED: verify the player, physics colliders, and boundary scene setup.");
    }
}
