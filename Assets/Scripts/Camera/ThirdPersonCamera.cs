using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Places the main camera behind and above a target with smooth third-person follow motion.</summary>
[RequireComponent(typeof(Camera))]
public sealed class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float targetHeight = 1.4f;
    [SerializeField, Min(0.1f)] private float distance = 6f;
    [SerializeField] private float pitch = 16f;
    [SerializeField] private float yaw;
    [SerializeField, Min(0.01f)] private float positionSmoothTime = 0.12f;
    [SerializeField, Min(0f)] private float rotationLerpSpeed = 14f;
    [Header("Look Controls")]
    [SerializeField, Min(0.01f)] private float mouseSensitivity = 0.12f;
    [SerializeField, Min(1f)] private float controllerSensitivity = 150f;
    [SerializeField] private float minimumPitch = -35f;
    [SerializeField] private float maximumPitch = 70f;
    [SerializeField] private bool invertVerticalLook;

    private Vector3 followVelocity;
    private bool lookEnabled = true;

    public Transform Target => target;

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
        transform.SetPositionAndRotation(GetPivot() - rotation * Vector3.forward * distance, rotation);
    }

    /// <summary>Allows a transition sequence to temporarily own the camera rotation.</summary>
    public void SetLookEnabled(bool enabled) => lookEnabled = enabled;

    private void FollowTarget(float deltaTime)
    {
        Quaternion rotation = GetDesiredRotation();
        Vector3 desiredPosition = GetPivot() - rotation * Vector3.forward * distance;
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
    private Vector3 GetPivot() => target.position + Vector3.up * targetHeight;
}
