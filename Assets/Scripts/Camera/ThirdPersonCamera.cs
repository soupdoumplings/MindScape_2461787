using UnityEngine;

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

    private Vector3 followVelocity;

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

    /// <summary>Moves the camera directly to its current follow position; useful after scene setup.</summary>
    public void SnapToTarget()
    {
        Quaternion rotation = GetDesiredRotation();
        transform.SetPositionAndRotation(GetPivot() - rotation * Vector3.forward * distance, rotation);
    }

    private void FollowTarget(float deltaTime)
    {
        Quaternion rotation = GetDesiredRotation();
        Vector3 desiredPosition = GetPivot() - rotation * Vector3.forward * distance;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref followVelocity, positionSmoothTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 1f - Mathf.Exp(-rotationLerpSpeed * deltaTime));
    }

    private Quaternion GetDesiredRotation() => Quaternion.Euler(pitch, yaw, 0f);
    private Vector3 GetPivot() => target.position + Vector3.up * targetHeight;
}
