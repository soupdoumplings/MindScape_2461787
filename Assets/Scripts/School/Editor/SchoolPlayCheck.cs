using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Beat = SchoolLesson.Beat;

public static class SchoolPlayCheck
{
    const string Flag = "Kalpana.SchoolCheck";
    static double start, next;
    static int step;
    static InputSettings original;

    public static void Run()
    {
        if (!Application.isBatchMode) throw new InvalidOperationException("Batch mode only");
        EditorSceneManager.OpenScene("Assets/Scenes/UI/MainMenu.unity");
        SessionState.SetBool(Flag,true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnEnterPlayMode]
    static void Enter(EnterPlayModeOptions options)
    {
        if (!SessionState.GetBool(Flag,false)) return;
        original = InputSystem.settings;
        var settings = UnityEngine.Object.Instantiate(original);
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings = settings;
        start = EditorApplication.timeSinceStartup;
        EditorApplication.update += Tick;
    }

    static void Require(bool condition, string why)
    {
        if (!condition) throw new InvalidOperationException(why);
    }

    static void Tick()
    {
        try
        {
            double now = EditorApplication.timeSinceStartup;
            Require(now-start < 80, "Timeout at step " + step);
            if (!EditorApplication.isPlaying || now < next || Time.frameCount < 5) return;

            if (step == 0)
            {
                var button = GameObject.Find("Pip's Classroom");
                if (!button) return;
                Require(GameObject.Find("Pip's Birthday"), "Birthday menu link missing");
                button.GetComponent<Button>().onClick.Invoke();
            }
            else if (step == 6)
            {
                if (SceneManager.GetActiveScene().name != "MainMenu" || !GameObject.Find("Pip's Classroom")) return;
                Debug.Log("[School] PASS menu, face marks, keyboard, gamepad, nine combinations, drawing, replay, return");
                Finish(0);
                return;
            }
            else
            {
                var lesson = UnityEngine.Object.FindAnyObjectByType<SchoolLesson>();
                if (!lesson || !lesson.TryGetComponent<SchoolDesk>(out var desk)) return;
                switch (step)
                {
                    case 1:
                        Require(lesson.Current == Beat.Assignment && !desk.BluePaper && !desk.Drawing, "Initial state");
                        var room = GameObject.Find("Monday morning").transform;
                        foreach (string name in new[]{"Miss Vale","At the next desk","Back left","Back right"})
                            Require(room.Find(name).GetComponent<Renderer>().sharedMaterial.shader.name == "Kalpana/FaceInk", name);
                        Require(room.Find("Classroom").GetComponent<Renderer>().sharedMaterial.GetTexture("_Day"), "Room image");
                        Capture("Classroom");
                        InputSystem.QueueStateEvent(InputSystem.AddDevice<Keyboard>(),new KeyboardState(Key.E, Key.M));
                        break;
                    case 2:
                        Require(lesson.Current == Beat.Question && lesson.ReducedMotion, "Keyboard advance and motion toggle");
                        InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());
                        InputSystem.QueueStateEvent(InputSystem.AddDevice<Gamepad>(),new GamepadState().WithButton(GamepadButton.South));
                        break;
                    case 3:
                        Require(lesson.Current == Beat.Rush, "Gamepad advance");
                        InputSystem.QueueStateEvent(Gamepad.current,new GamepadState().WithButton(GamepadButton.West).WithButton(GamepadButton.LeftShoulder));
                        break;
                    case 4:
                        Require(lesson.Current == Beat.Overwhelmed && lesson.Task == 1 && !lesson.ReducedMotion, "Pencil focus");
                        lesson.Choose(2);
                        lesson.Choose(0);
                        lesson.Choose(0);
                        Require(desk.BluePaper && !desk.Drawing, "Blue page");
                        lesson.Choose(0);
                        break;
                    case 5:
                        Require(desk.Drawing, "Roof");
                        Capture("Drawing");
                        Require(!ShaderUtil.ShaderHasError(Resources.Load<Shader>("Kalpana/Stationery")), "Desk shader failed");
                        lesson.Choose(0);
                        lesson.Choose(0);
                        for (int i=0; i<9; i++)
                        {
                            Require(lesson.Current == Beat.Assignment && !desk.BluePaper && !desk.Drawing, "Replay");
                            lesson.Choose(0);
                            lesson.Choose(0);
                            lesson.Choose(i/3);
                            lesson.Choose(i%3);
                            Require(lesson.Task == i/3 && lesson.Response == i%3, "Branch mismatch");
                            for (int j=0; j<4; j++) lesson.Choose(0);
                            Require(lesson.Current == Beat.Finish && desk.Drawing && desk.BluePaper, "Finish");
                            lesson.Choose(i==8 ? 1 : 0);
                        }
                        break;
                }
            }
            step++;
            next = EditorApplication.timeSinceStartup + (step == 5 ? 1.65 : .9);
        }
        catch (Exception e) { Debug.LogException(e); Finish(1); }
    }

    static void Capture(string name)
    {
        if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
        var cam = Camera.main;
        var old = RenderTexture.active;
        var target = RenderTexture.GetTemporary(1440,810,24);
        var image = new Texture2D(1440,810,TextureFormat.RGB24,false);
        try
        {
            cam.targetTexture = target;
            cam.Render();
            RenderTexture.active = target;
            image.ReadPixels(new Rect(0,0,1440,810),0,0);
            File.WriteAllBytes($"Logs/School{name}.png", image.EncodeToPNG());
        }
        finally
        {
            cam.targetTexture = null;
            RenderTexture.active = old;
            RenderTexture.ReleaseTemporary(target);
            UnityEngine.Object.Destroy(image);
        }
    }

    static void Finish(int code)
    {
        SessionState.EraseBool(Flag);
        EditorApplication.update -= Tick;
        if (original) InputSystem.settings = original;
        EditorApplication.Exit(code);
    }
}
