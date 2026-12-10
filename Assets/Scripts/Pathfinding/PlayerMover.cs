using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 4.5f;

    private Rigidbody body;
    public Vector3 PlanarVelocity { get; private set; }
    public bool InputEnabled { get; private set; } = true;
    public string ActiveInputDevice { get; private set; } = "None";
    public float MovementSpeed => movementSpeed;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.freezeRotation = true;
    }

    private void OnValidate()
    {
        movementSpeed = Mathf.Max(0f, movementSpeed);
    }

    private void FixedUpdate()
    {
        if (!InputEnabled || Time.timeScale <= 0f)
        {
            StopMovement();
            return;
        }

        Vector2 keyboardInput = ReadKeyboardInput();
        Vector2 controllerInput = ReadControllerInput();
        Vector2 input = controllerInput.sqrMagnitude > 0.0001f ? controllerInput : keyboardInput;
        ActiveInputDevice = controllerInput.sqrMagnitude > 0.0001f
            ? "Controller"
            : keyboardInput.sqrMagnitude > 0.0001f ? "Keyboard" : "None";

        input = Vector2.ClampMagnitude(input, 1f);
        Vector3 desiredVelocity = new Vector3(input.x, 0f, input.y) * movementSpeed;
        PlanarVelocity = desiredVelocity;
        body.linearVelocity = new Vector3(desiredVelocity.x, body.linearVelocity.y, desiredVelocity.z);

        if (desiredVelocity.sqrMagnitude > 0.01f)
            transform.forward = Vector3.Slerp(transform.forward, desiredVelocity.normalized, 14f * Time.fixedDeltaTime);
    }

    /// <summary>Lets menus, pause systems and tests block motion without disabling the component.</summary>
    public void SetInputEnabled(bool enabled)
    {
        InputEnabled = enabled;
        if (!enabled)
            StopMovement();
    }

    private static Vector2 ReadKeyboardInput()
    {
        Vector2 input = Vector2.zero;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) input.y += 1f;
            if (Keyboard.current.sKey.isPressed) input.y -= 1f;
            if (Keyboard.current.dKey.isPressed) input.x += 1f;
            if (Keyboard.current.aKey.isPressed) input.x -= 1f;
        }
        return input;
    }

    private static Vector2 ReadControllerInput()
    {
        if (Gamepad.current == null)
            return Vector2.zero;

        Vector2 stick = Gamepad.current.leftStick.ReadValue();
        Vector2 dpad = Gamepad.current.dpad.ReadValue();
        return Vector2.ClampMagnitude(stick + dpad, 1f);
    }

    private void StopMovement()
    {
        PlanarVelocity = Vector3.zero;
        ActiveInputDevice = "None";
        if (body != null)
            body.linearVelocity = new Vector3(0f, body.linearVelocity.y, 0f);
    }
}
