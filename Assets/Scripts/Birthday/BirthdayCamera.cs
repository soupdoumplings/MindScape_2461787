using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>All birthday shots share Pip's eye position. Looking around releases a story cue.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public sealed class BirthdayCamera : MonoBehaviour
{
    private const float EyeHeight = 1.1f;
    private static readonly Vector3 Cake = new Vector3(2.1f, 1.01f, 2.45f);

    private Transform child;
    private Transform parent;
    private Vector2 angles;
    private Vector2 target;
    private Vector2 velocity;
    private Vector3 guide;
    private bool followingGuide;
    private bool followingParent;

    public bool ReducedMotion { get; set; }

    private Vector3 Eye => child.position + Vector3.up * EyeHeight;
    private Vector3 Face => parent.position + Vector3.up * 1.45f;

    public void Setup(Transform pip, Transform parentActor)
    {
        child = pip;
        parent = parentActor;
        var lens = GetComponent<Camera>();
        lens.orthographic = false;
        lens.fieldOfView = 47f;
        lens.nearClipPlane = 0.03f;
        SetShot("intro", true);
    }

    public void SetShot(string shot, bool immediate = false)
    {
        if (!child) return;
        followingParent = false;
        followingGuide = false;
        if (shot == "board") GetComponent<Camera>().fieldOfView = 61f;
        if (shot == "reunion" && immediate) GetComponent<Camera>().fieldOfView = 49f;
        switch (shot)
        {
            case "intro":
                Vector3 midpoint = (Cake - Eye).normalized;
                if (parent) midpoint += (Face - Eye).normalized;
                Point(midpoint);
                break;
            case "shift":
                Point(Cake - Eye);
                break;
            case "board":
                Point(new Vector3(3f, .96f, 3f) - Eye);
                break;
            case "reunion":
            case "closing":
                followingParent = parent != null;
                if (followingParent) Point(Face - Eye);
                break;
        }
        if (immediate || ReducedMotion || !isActiveAndEnabled) Snap();
    }

    public void AimAt(Vector3 world)
    {
        if (!child) return;
        guide = world;
        followingGuide = true;
        followingParent = false;
        AimAtGuide();
        if (ReducedMotion || !isActiveAndEnabled) Snap();
    }

    private void AimAtGuide()
    {
        Vector3 delta = guide - Eye;
        // Stop before passing over a light would spin the camera or point into the floor.
        if (delta.x * delta.x + delta.z * delta.z < .25f)
        {
            followingGuide = false;
            return;
        }
        Point(delta);
        target.y = Mathf.Min(target.y, 32f);
    }

    private void Point(Vector3 direction)
    {
        float horizontal = new Vector2(direction.x, direction.z).magnitude;
        if (horizontal < .001f) return;
        target.x = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        target.y = Mathf.Clamp(-Mathf.Atan2(direction.y, horizontal) * Mathf.Rad2Deg, -76f, 76f);
    }

    private void LateUpdate()
    {
        if (!child) return;
        float dt = Time.unscaledDeltaTime;
        Vector2 look = Vector2.zero;
        if (Application.isFocused)
        {
            var mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed)
                look += mouse.delta.ReadValue() * .13f;
            if (Gamepad.current != null)
            {
                Vector2 stick = Gamepad.current.rightStick.ReadValue();
                if (stick.sqrMagnitude > .01f) look += stick * (125f * dt);
            }
        }

        if (look.sqrMagnitude > 0f)
        {
            if (followingParent || followingGuide)
            {
                target = angles;
                velocity = Vector2.zero;
            }
            followingParent = followingGuide = false;
            float sensitivity = GameSettings.Instance ? GameSettings.Instance.Sensitivity : 1f;
            target.x += look.x * sensitivity;
            target.y = Mathf.Clamp(target.y - look.y * sensitivity, -76f, 76f);
        }
        else if (followingParent && parent) Point(Face - Eye);
        else if (followingGuide) AimAtGuide();

        if (ReducedMotion)
        {
            Snap();
            return;
        }

        float damping = followingGuide || followingParent ? .19f : .075f;
        angles.x = Mathf.SmoothDampAngle(angles.x, target.x, ref velocity.x, damping, 240f, dt);
        angles.y = Mathf.SmoothDampAngle(angles.y, target.y, ref velocity.y, damping, 240f, dt);
        Apply();
    }

    private void Snap()
    {
        velocity = Vector2.zero;
        angles = target;
        Apply();
    }

    private void Apply()
    {
        transform.SetPositionAndRotation(Eye, Quaternion.Euler(angles.y, angles.x, 0f));
    }
}
