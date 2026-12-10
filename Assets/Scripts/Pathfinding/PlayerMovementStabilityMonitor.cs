using UnityEngine;

/// <summary>Development-only guard against invalid velocity or teleport-like movement.</summary>
[RequireComponent(typeof(PlayerMover))]
public sealed class PlayerMovementStabilityMonitor : MonoBehaviour
{
    [SerializeField, Min(0f)] private float movementTolerance = 0.2f;

    private PlayerMover mover;
    private Vector3 previousPosition;
    private bool hasPreviousPosition;

    public bool IsStable { get; private set; } = true;

    private void Awake()
    {
        mover = GetComponent<PlayerMover>();
    }

    private void FixedUpdate()
    {
        Vector3 position = transform.position;
        if (hasPreviousPosition)
        {
            float maximumStep = mover.MovementSpeed * Time.fixedDeltaTime + movementTolerance;
            float actualStep = Vector3.Distance(position, previousPosition);
            Vector3 velocity = mover.PlanarVelocity;

            if (!float.IsFinite(velocity.x) || !float.IsFinite(velocity.z) || actualStep > maximumStep)
            {
                IsStable = false;
                Debug.LogError($"[Movement Test] Unstable movement detected. Step={actualStep:0.###}, limit={maximumStep:0.###}, velocity={velocity}.");
            }
        }

        previousPosition = position;
        hasPreviousPosition = true;
    }
}
