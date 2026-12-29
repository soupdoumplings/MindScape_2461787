using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Camera))]
public sealed class SchoolLesson : MonoBehaviour
{
    public enum Beat { Assignment, Question, Rush, Overwhelmed, Help, OneThing, Blue, Roof, Finish }
    public Beat Current { get; private set; }
    public int Task { get; private set; }
    public int Response { get; private set; }
    public bool ReducedMotion { get; private set; }

    static readonly string[] Next = { "Continue" };
    static readonly string[] Errands = { "Find the paper", "Find a pencil", "Look at Miss Vale" };
    static readonly string[] Signals = { "Ask for one step", "Point to the square", "Take a quiet moment" };
    static readonly string[] Again = { "Replay", "Main menu" };
    static readonly string[] Questions = {
        "Paper first. But where did the tray go?",
        "I found a pencil. Was I meant to write something?",
        "She’s still talking. Which thing was first again?"
    };

    public string[] Options => Current switch
    {
        Beat.Rush => Errands,
        Beat.Overwhelmed => Signals,
        Beat.Finish => Again,
        _ => Next
    };

    public (string speaker, string line) Caption => Current switch
    {
        Beat.Assignment => ("MISS VALE", "For Monday, draw a happy memory. Where were you? Who was there? What could you hear?"),
        Beat.Question => ("PIP", "What if the sound was a bad bit?"),
        Beat.Rush => ("MISS VALE", "One second, Pip. Paper first, then pencils, names at the top. Can somebody move those chairs?"),
        Beat.Overwhelmed => ("PIP", Questions[Task]),
        Beat.Help when Response == 0 => ("PIP", "Could you tell me just the first bit?"),
        Beat.Help when Response == 1 => ("PIP", "I point at the first square. Miss Vale puts down her book."),
        Beat.Help => ("PIP", "For a moment I just listen to the little tick of the clock."),
        Beat.OneThing => ("MISS VALE", "Oh. I gave you rather a lot, didn’t I? Let’s start with one thing. Pick a piece of paper."),
        Beat.Blue => ("PIP", "Blue. Can I do the other two later?"),
        Beat.Roof => ("MISS VALE", "Of course. I’ll write them down so you don’t have to keep them in your head."),
        _ => ("PIP", "I draw the roof of our house. Mum’s in the kitchen. I can almost hear the kettle.")
    };

    SchoolDesk desk;
    readonly SchoolCaption panel = new();
    Vector2 aim;
    bool leaving;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        GetComponent<Camera>().fieldOfView = 54;
        desk = gameObject.AddComponent<SchoolDesk>();
        Focus();
        transform.rotation = Quaternion.Euler(aim.x, aim.y, 0);
    }

    void Focus()
    {
        // Pitch and yaw from Pip's fixed seat. The classroom is a panorama.
        aim = Current switch
        {
            Beat.Rush => new Vector2(10, 0),
            Beat.Overwhelmed when Task == 0 => new Vector2(40, -9),
            Beat.Overwhelmed when Task == 1 => new Vector2(41, 27),
            Beat.Question or Beat.Overwhelmed or Beat.OneThing => new Vector2(-4, -18),
            Beat.Help when Response == 1 => new Vector2(-5, -10),
            Beat.Help when Response == 2 => new Vector2(-10, -28),
            Beat.Help => new Vector2(-4, -18),
            Beat.Blue or Beat.Roof or Beat.Finish => new Vector2(44, 0),
            _ => new Vector2(2, 0)
        };
        desk.SetPage(Current >= Beat.Blue, Current >= Beat.Roof, Current == Beat.Roof && !ReducedMotion);
    }

    public void Choose(int index)
    {
        if (leaving || index < 0 || index >= Options.Length) return;
        if (Current == Beat.Finish)
        {
            if (index == 1) { ReturnToMenu(); return; }
            Current = Beat.Assignment;
            Task = Response = 0;
        }
        else
        {
            if (Current == Beat.Rush) Task = index;
            if (Current == Beat.Overwhelmed) Response = index;
            Current++;
        }
        Focus();
    }

    void ReturnToMenu()
    {
        leaving = true;
        SceneManager.LoadScene("MainMenu");
    }

    void Update()
    {
        if (leaving || Time.timeScale <= 0) return;
        var key = Keyboard.current;
        var mouse = Mouse.current;
        var pad = Gamepad.current;
        if (key?.escapeKey.wasPressedThisFrame == true || pad?.startButton.wasPressedThisFrame == true)
        {
            ReturnToMenu();
            return;
        }
        if (key?.mKey.wasPressedThisFrame == true || pad?.leftShoulder.wasPressedThisFrame == true)
        {
            ReducedMotion = !ReducedMotion;
            if (ReducedMotion) desk.FinishDrawing();
        }

        Vector2 look = pad != null ? pad.rightStick.ReadValue() * (105f * Time.deltaTime) : Vector2.zero;
        if (mouse?.rightButton.isPressed == true) look += mouse.delta.ReadValue() * .13f;
        aim.x = Mathf.Clamp(aim.x - look.y, -55, 67);
        aim.y = Mathf.Repeat(aim.y + look.x + 180, 360) - 180;

        int index = panel.Click(Current, Options.Length);
        if (key?.eKey.wasPressedThisFrame == true || key?.enterKey.wasPressedThisFrame == true ||
            key?.spaceKey.wasPressedThisFrame == true || key?.digit1Key.wasPressedThisFrame == true ||
            pad?.buttonSouth.wasPressedThisFrame == true) index = 0;
        else if (key?.digit2Key.wasPressedThisFrame == true || pad?.buttonWest.wasPressedThisFrame == true) index = 1;
        else if (key?.digit3Key.wasPressedThisFrame == true || pad?.buttonNorth.wasPressedThisFrame == true) index = 2;
        if (index >= 0) Choose(index);

        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(aim.x, aim.y, 0),
            ReducedMotion ? 1 : 1 - Mathf.Exp(-7f * Time.deltaTime));
    }

    void OnGUI()
    {
        if (!leaving) panel.Draw(this);
    }
}
