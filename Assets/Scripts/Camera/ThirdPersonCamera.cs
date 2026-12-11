using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Places the main camera behind and above a target with smooth third-person follow motion.</summary>
[RequireComponent(typeof(Camera))]
public sealed class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float targetHeight = 1.4f;
    [SerializeField, Min(0.1f)] private float thirdPersonDistance = 6f;
    [SerializeField, Min(0.01f)] private float firstPersonDistance = 0.08f;
    [SerializeField] private float pitch = 16f;
    [SerializeField] private float yaw;
    [SerializeField, Min(0.01f)] private float positionSmoothTime = 0.12f;
    [SerializeField, Min(0f)] private float rotationLerpSpeed = 14f;
    [Header("Perspective Transition")]
    [SerializeField] private float firstPersonTargetHeight = 0.55f;
    [SerializeField, Min(0.01f)] private float transitionSmoothTime = 0.28f;
    [Header("Camera Collision")]
    [SerializeField, Min(0.01f)] private float collisionRadius = 0.22f;
    [SerializeField, Min(0f)] private float collisionPadding = 0.08f;
    [SerializeField] private LayerMask collisionLayers = ~0;
    [Header("Look Controls")]
    [SerializeField, Min(0.01f)] private float mouseSensitivity = 0.12f;
    [SerializeField, Min(1f)] private float controllerSensitivity = 150f;
    [SerializeField] private float minimumPitch = -35f;
    [SerializeField] private float maximumPitch = 70f;
    [SerializeField] private bool invertVerticalLook;

    private Vector3 followVelocity;
    private float distanceVelocity;
    private float targetHeightVelocity;
    private float activeDistance;
    private float activeTargetHeight;
    private bool lookEnabled = true;
    private bool firstPerson;

    public Transform Target => target;
    public bool IsFirstPerson => firstPerson;

    private void Awake()
    {
        if (target == null)
        {
            GridPlayerMover gridPlayer = FindAnyObjectByType<GridPlayerMover>();
            target = gridPlayer != null ? gridPlayer.transform : FindAnyObjectByType<PlayerMover>()?.transform;
        }
    }

    private void Start()
    {
        if (target == null)
        {
            enabled = false;
            Debug.LogError("ThirdPersonCamera needs a player target.");
            return;
        }

        if (Mathf.Approximately(yaw, 0f))
            yaw = target.eulerAngles.y;

        activeDistance = thirdPersonDistance;
        activeTargetHeight = targetHeight;
        SnapToTarget();
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        FollowTarget(Time.deltaTime);
    }

    private void Update()
    {
        if (lookEnabled)
            ReadLookInput();
    }

    /// <summary>Moves the camera directly to its current follow position; useful after scene setup.</summary>
    public void SnapToTarget()
    {
        Quaternion rotation = GetDesiredRotation();
        Vector3 pivot = GetPivot();
        transform.SetPositionAndRotation(ResolveCollision(pivot, rotation, activeDistance), rotation);
    }

    /// <summary>Allows a transition sequence to temporarily own the camera rotation.</summary>
    public void SetLookEnabled(bool enabled) => lookEnabled = enabled;

    /// <summary>Smoothly zooms between the normal follow view and a close first-person view.</summary>
    public void SetFirstPerson(bool enabled)
    {
        firstPerson = enabled;
    }

    private void FollowTarget(float deltaTime)
    {
        Quaternion rotation = GetDesiredRotation();
        float desiredDistance = firstPerson ? firstPersonDistance : thirdPersonDistance;
        float desiredHeight = firstPerson ? firstPersonTargetHeight : targetHeight;
        activeDistance = Mathf.SmoothDamp(activeDistance, desiredDistance, ref distanceVelocity, transitionSmoothTime);
        activeTargetHeight = Mathf.SmoothDamp(activeTargetHeight, desiredHeight, ref targetHeightVelocity, transitionSmoothTime);
        Vector3 desiredPosition = ResolveCollision(GetPivot(), rotation, activeDistance);
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref followVelocity, positionSmoothTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 1f - Mathf.Exp(-rotationLerpSpeed * deltaTime));
    }

    private void ReadLookInput()
    {
        Vector2 look = Vector2.zero;
        if (Mouse.current != null && Mouse.current.rightButton.isPressed)
            look += Mouse.current.delta.ReadValue() * mouseSensitivity;

        if (Gamepad.current != null)
            look += Gamepad.current.rightStick.ReadValue() * (controllerSensitivity * Time.unscaledDeltaTime);

        if (look.sqrMagnitude <= 0f)
            return;

        yaw += look.x;
        float vertical = invertVerticalLook ? look.y : -look.y;
        pitch = Mathf.Clamp(pitch + vertical, minimumPitch, maximumPitch);
    }

    private Quaternion GetDesiredRotation() => Quaternion.Euler(pitch, yaw, 0f);
    private Vector3 ResolveCollision(Vector3 pivot, Quaternion rotation, float desiredDistance)
    {
        Vector3 direction = -(rotation * Vector3.forward);
        if (desiredDistance > firstPersonDistance + 0.01f && Physics.SphereCast(
                pivot, collisionRadius, direction, out RaycastHit hit, desiredDistance,
                collisionLayers, QueryTriggerInteraction.Ignore))
        {
            return pivot + direction * Mathf.Max(0.05f, hit.distance - collisionPadding);
        }

        return pivot + direction * desiredDistance;
    }

    private Vector3 GetPivot() => target.position + Vector3.up * activeTargetHeight;
}
