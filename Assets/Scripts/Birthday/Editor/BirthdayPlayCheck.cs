using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Beat = BirthdayDemo.Beat;

// Batch entry point. Runs only when explicitly invoked with -executeMethod BirthdayPlayCheck.Run.
public static class BirthdayPlayCheck
{
    const string Flag = "Mindscape.BirthdayPlayCheck";
    static double started, next;
    static int pass, step;
    static bool waited;
    static int frame;
    static Keyboard keyboard;
    static Gamepad pad;
    static bool sentAdvance;
    static InputSettings originalSettings;

    public static void Run()
    {
        if (!Application.isBatchMode) throw new InvalidOperationException("Batch mode only");
        EditorSceneManager.OpenScene("Assets/Scenes/Features/WorldShiftTest.unity");
        SessionState.SetBool(Flag,true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnEnterPlayMode]
    static void Enter(EnterPlayModeOptions options)
    {
        if (!SessionState.GetBool(Flag,false)) return;
        // Batch mode has no focused Game view. Only change an in-memory copy.
        originalSettings = InputSystem.settings;
        var settings = UnityEngine.Object.Instantiate(originalSettings);
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings = settings;
        started = EditorApplication.timeSinceStartup;
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }

    static void Expect(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    static void CheckActors(BirthdayDemo demo, GridPlayerMover pip, bool fantasy)
    {
        void Check(Transform anchor, string name, bool expected)
        {
            var model = anchor.Find(name);
            Expect(model && model.gameObject.activeInHierarchy == expected, name + " visibility");
            if (!expected) return;
            Expect(model.GetComponentsInChildren<Renderer>().Length > 0, name + " missing renderers");
            foreach (var mesh in model.GetComponentsInChildren<MeshFilter>())
                Expect(mesh.sharedMesh && mesh.sharedMesh.vertexCount > 0, mesh.name + " missing geometry");
        }
        Check(pip.transform, "Pip (human)", !fantasy);
        Check(pip.transform, "Pip (spaniel)", fantasy);
        Check(demo.ParentActor, "Mum", !fantasy);
        Check(demo.ParentActor, "Ember", fantasy);
        var real = demo.ParentActor.Find("Mum");
        var fox = demo.ParentActor.Find("Ember");
        var ink = real.Find("Unseen");
        Expect(ink && ink.gameObject.activeInHierarchy == !fantasy, "Real world face ink");
        Expect(!fox.Find("Unseen") && fox.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length>0, "Fox rig");
        Expect(real.GetComponentInChildren<SkinnedMeshRenderer>(true).sharedMaterial.shader.name=="Kalpana/Silhouette",
            "Silhouette material missing");
        Expect(pip.transform.position == new Vector3(3,0,1), "Pip shifted away from home");
        var eye = Camera.main.transform;
        Expect(eye.position == pip.transform.position + Vector3.up*1.1f, "Camera left Pip's eyes");
        var hand = eye.GetComponentInChildren<BirthdayKeepsake>();
        Expect(hand && hand.transform.Find(fantasy ? "Pip's paw" : "Pip's hand").gameObject.activeInHierarchy, "Missing hand");
    }

    static void Tick()
    {
        double now = EditorApplication.timeSinceStartup;
        try
        {
            Expect(now - started < 90, "Play check timed out");
            if (!EditorApplication.isPlaying || Time.frameCount < 4 || frame == Time.frameCount || now < next) return;
            frame = Time.frameCount;
            var demo = UnityEngine.Object.FindAnyObjectByType<BirthdayDemo>();
            if (!demo || !demo.ParentActor) return;
            var grid = demo.GetComponent<Grid3D>();
            var pip = UnityEngine.Object.FindAnyObjectByType<GridPlayerMover>();
            var a = new Vector3Int(3,0,4);
            var b = new Vector3Int(5,0,4);
            switch (demo.Current)
            {
                case Beat.Cake:
                    CheckActors(demo,pip,false);
                    Expect(grid.IsWalkable(a) && !grid.IsWalkable(b), "Kitchen gates");
                    Expect(!grid.IsWalkable(new Vector3Int(2,0,2)), "Cake must block movement");
                    Capture("Kitchen");
                    Expect(!sentAdvance, "Advance input did not reach the demo");
                    sentAdvance = true;
                    if (pass==0)
                    {
                        keyboard = InputSystem.AddDevice<Keyboard>();
                        InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.E));
                    }
                    else
                    {
                        pad = InputSystem.AddDevice<Gamepad>();
                        InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.South));
                    }
                    next = EditorApplication.timeSinceStartup + .6;
                    return;
                case Beat.Lights:
                    if (pass==0) InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                    else InputSystem.QueueStateEvent(pad,new GamepadState());
                    sentAdvance = false;
                    break;
                case Beat.Garden:
                    CheckActors(demo,pip,true);
                    Expect(demo.InFantasy && demo.Stress == 75 && !grid.IsWalkable(a) && !grid.IsWalkable(b), "Fantasy entry");
                    Capture("Grove");
                    break;
                case Beat.Trail:
                    if (step==0)
                    {
                        Capture("Garden");
                        if (pass==0) InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W));
                        else InputSystem.QueueStateEvent(pad,new GamepadState {leftStick = Vector2.up});
                        step++;
                        return;
                    }
                    if (step==1)
                    {
                        if (!pip.IsMoving) return;
                        if (pass==0) InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                        else InputSystem.QueueStateEvent(pad,new GamepadState());
                        step++;
                        return;
                    }
                    if (pip.IsMoving) return;
                    if (step==2)
                    {
                        var west = new Vector3Int(2,0,1);
                        var north = new Vector3Int(3,0,2);
                        Expect(pip.CurrentCell == west || pip.CurrentCell == north, "Forward input missed the light");
                        Expect(pip.TryMove(pip.CurrentCell == west ? GridPlayerMover.MoveDirection.Up :
                            GridPlayerMover.MoveDirection.Left),"Second step");
                        step++;
                        return;
                    }
                    if (step==3)
                    {
                        if (demo.LitCount == 0) return;
                        Expect(!pip.TryMove(GridPlayerMover.MoveDirection.Left),"Walked through cake");
                        step++;
                    }
                    break;
                case Beat.Invite:
                    Expect(grid.IsWalkable(b) && !grid.IsWalkable(a) && demo.LitCount==3,"Lanterns");
                    Expect(pip.transform.position==new Vector3(3,0,1),"Wrong return cell");
                    demo.Choose(waited ? pass : 2);
                    next=now+.2;
                    return;
                case Beat.Wait:
                    Expect(demo.ParentActor.position==new Vector3(3,0,6),"Moved without invitation");
                    waited=true;
                    break;
                case Beat.Shift:
                case Beat.Approach:
                    return;
                case Beat.Knock:
                    Capture("Fox");
                    Expect(demo.ParentActor.position==(pass==0 ? new Vector3(4,0,1) : new Vector3(5,0,3)),"Distance choice");
                    Expect(demo.GetComponent<AStarPathfinder>().LastPathCost==(pass==0 ? 80 : 50),"Route cost");
                    break;
                case Beat.Answer:
                    CheckActors(demo,pip,false);
                    Expect(demo.ParentActor.position==(pass==0 ? new Vector3(4,0,1) : new Vector3(5,0,3)),"Mum lost her place");
                    Expect(!demo.InFantasy && demo.Stress<=35 && grid.IsWalkable(a) && !grid.IsWalkable(b),"Return to kitchen");
                    Capture("Reunion");
                    break;
                case Beat.End:
                    Capture("Stone");
                    if (++pass==2)
                    {
                        Debug.Log("[Birthday] PASS: keyboard and gamepad advance, human and fantasy models, movement, cake boundary, lanterns, waiting, both A* routes, replay and return");
                        Finish(0);
                        return;
                    }
                    waited=false;
                    step=0;
                    break;
            }
            demo.Choose(0);
            next = now + (demo.Current == Beat.Stone || demo.Current == Beat.Trail ? 1.25 : .25);
        }
        catch (Exception ex) { Debug.LogException(ex); Finish(1); }
    }

    static void Capture(string name)
    {
        if (pass!=0 || SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null) return;
        var cam=UnityEngine.Object.FindAnyObjectByType<BirthdayCamera>().GetComponent<Camera>();
        Expect(cam.isActiveAndEnabled, "Cinematic camera is disabled");
        var target=RenderTexture.GetTemporary(1440,810,24);
        var before=RenderTexture.active;
        var tex=new Texture2D(1440,810,TextureFormat.RGB24,false);
        try
        {
            cam.targetTexture=target;
            cam.Render();
            RenderTexture.active=target;
            tex.ReadPixels(new Rect(0,0,1440,810),0,0);
            File.WriteAllBytes("Logs/Birthday"+name+".png",tex.EncodeToPNG());
        }
        finally
        {
            cam.targetTexture=null;
            RenderTexture.active=before;
            RenderTexture.ReleaseTemporary(target);
            UnityEngine.Object.Destroy(tex);
        }
    }

    static void Finish(int code)
    {
        SessionState.EraseBool(Flag);
        if (originalSettings) InputSystem.settings = originalSettings;
        EditorApplication.update -= Tick;
        EditorApplication.Exit(code);
    }
}
