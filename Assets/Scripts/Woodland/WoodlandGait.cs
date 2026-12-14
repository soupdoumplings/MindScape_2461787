using UnityEngine;

// Animate the visual rig from actual travel, including stops against walls.
public sealed class WoodlandGait : MonoBehaviour
{
    public Transform body, leftLeg, rightLeg, leftArm, rightArm, tail;
    [Min(0.1f)] public float strideLength = 0.85f;
    Vector3 previous, rest;
    float phase, blend;

    void OnEnable()
    {
        if (!body || !leftLeg || !rightLeg || !leftArm || !rightArm || !tail)
        {
            Debug.LogWarning("Assign the torso, hips, shoulders and tail to animate this character.", this);
            enabled = false;
            return;
        }
        previous = transform.position;
        rest = body.localPosition;
    }

    void LateUpdate()
    {
        float dt = Time.deltaTime;
        if (dt <= 0) return;
        Vector3 step = transform.position - previous;
        previous = transform.position;
        step.y = 0;
        float travel = step.magnitude;
        blend = Mathf.MoveTowards(blend, Mathf.Clamp01(travel / dt / 1.2f), dt * 5);
        phase += Mathf.Min(travel, 0.2f) * (2 * Mathf.PI / strideLength);
        float swing = Mathf.Sin(phase) * blend;
        leftLeg.localRotation = Quaternion.Euler(30 * swing, 0, 0);
        rightLeg.localRotation = Quaternion.Euler(-30 * swing, 0, 0);
        leftArm.localRotation = Quaternion.Euler(-23 * swing, 0, 0);
        rightArm.localRotation = Quaternion.Euler(23 * swing, 0, 0);
        body.localPosition = rest + Vector3.up * (0.011f * Mathf.Sin(Time.time * 2.4f) + 0.033f * Mathf.Abs(swing));
        tail.localRotation = Quaternion.Euler(0, Mathf.Sin(Time.time * 3.5f) * (8 + 8 * blend), 0);
    }

    void OnDisable()
    {
        if (!body || !leftLeg || !rightLeg || !leftArm || !rightArm || !tail) return;
        body.localPosition = rest;
        leftLeg.localRotation = rightLeg.localRotation = Quaternion.identity;
        leftArm.localRotation = rightArm.localRotation = tail.localRotation = Quaternion.identity;
    }
}
