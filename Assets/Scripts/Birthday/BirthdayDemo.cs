using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// A scene-local story sequence. The disabled AStarPathfinder is a query service:
// its sandbox click-to-edit behaviour must never see story input.
public sealed class BirthdayDemo : MonoBehaviour
{
    [SerializeField] GameObject pipPrefab;
    [SerializeField] Camera sceneCamera;
    [SerializeField] GridPlayerMover pip;
    [SerializeField] bool reducedMotion;

    public enum Beat { Cake, Lights, Crowd, Shift, Garden, Trail, Invite, Wait, Approach, Knock, Answer, Smile, Stone, End }
    public Beat Current { get; private set; }
    public int Stress { get; private set; }
    public bool InFantasy { get; private set; }
    public int LitCount { get; private set; }
    public Transform ParentActor { get; private set; }

    static readonly Vector3Int Home = new(3,0,1), GateA = new(3,0,4), GateB = new(5,0,4);
    static readonly Vector3Int[] Lights = { new(2,0,2), new(4,0,3), new(5,0,1) };
    readonly List<GridNode> route = new();
    Grid3D board;
    BirthdayCamera lens;
    BirthdayKeepsake keepsake;
    BirthdayStage stage;
    BirthdayOverlay overlay;
    GameObject mum, ember, child, spaniel;
    Vector3 lastPosition;
    float fade;
    bool nearby, assisting;
    int handledFrame = -1;

    void Start()
    {
        board = GetComponent<Grid3D>();
        sceneCamera.gameObject.tag = "MainCamera";
        sceneCamera.enabled = true;
        sceneCamera.rect = new Rect(0,0,1,1);
        sceneCamera.cullingMask = ~0;
        sceneCamera.clearFlags = CameraClearFlags.SolidColor;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        pip.SetPlayerInputEnabled(false);
        // The child owns movement. Both appearances share one position and facing.
        child = BirthdayProps.CreateChild(pip.transform);
        child.name = "Pip (human)";
        spaniel = Instantiate(pipPrefab, pip.transform, false);
        spaniel.name = "Pip (spaniel)";
        // Leave a silhouette on the floor, without looking through Pip's head.
        foreach (var body in pip.GetComponentsInChildren<Renderer>(true))
            body.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
        pip.transform.rotation = Quaternion.identity;
        lastPosition = pip.transform.position;
        stage = gameObject.AddComponent<BirthdayStage>();
        stage.Build(sceneCamera, Lights, Home);
        ParentActor = new GameObject("Story actors").transform;
        ParentActor.position = new Vector3(2.85f,0,3.28f);
        ParentActor.rotation = Quaternion.Euler(0,180,0);
        mum = BirthdayActor.Create(ParentActor, sceneCamera, false);
        ember = BirthdayActor.Create(ParentActor, sceneCamera, true);
        SetWorld(false);
        lens = sceneCamera.gameObject.AddComponent<BirthdayCamera>();
        lens.ReducedMotion = reducedMotion;
        lens.Setup(pip.transform, ParentActor);
        var wrist = new GameObject("Pip's keepsake").transform;
        wrist.SetParent(sceneCamera.transform,false);
        keepsake = wrist.gameObject.AddComponent<BirthdayKeepsake>();
        overlay = new BirthdayOverlay();
        Stress = 20;
    }

    void SetWorld(bool fantasy)
    {
        InFantasy = fantasy;
        stage.ShowWorld(fantasy);
        child.SetActive(!fantasy);
        spaniel.SetActive(fantasy);
        mum.SetActive(!fantasy);
        ember.SetActive(fantasy);
        board.SetWalkable(GateA, !fantasy);
        board.SetWalkable(GateB, false);
        board.SetWalkable(new Vector3Int(2,0,2), fantasy);
        board.SetWalkable(new Vector3Int(1,0,2), !fantasy);
        if (keepsake) keepsake.Pose(fantasy,false,true);
    }

    void Update()
    {
        var key = Keyboard.current;
        var pad = Gamepad.current;
        if (key?.escapeKey.wasPressedThisFrame == true || pad?.startButton.wasPressedThisFrame == true)
        {
            SceneManager.LoadScene("MainMenu");
            return;
        }
        if (key?.mKey.wasPressedThisFrame == true || pad?.leftShoulder.wasPressedThisFrame == true)
        {
            reducedMotion = !reducedMotion;
            lens.ReducedMotion = reducedMotion;
        }
        if (key?.spaceKey.wasPressedThisFrame == true || key?.enterKey.wasPressedThisFrame == true ||
            key?.eKey.wasPressedThisFrame == true || pad?.buttonSouth.wasPressedThisFrame == true)
            Choose(0);
        else if (key?.digit2Key.wasPressedThisFrame == true || pad?.buttonWest.wasPressedThisFrame == true)
            Choose(1);
        else if (key?.digit3Key.wasPressedThisFrame == true || pad?.buttonNorth.wasPressedThisFrame == true)
            Choose(2);
        else
        {
            int action = overlay.Click(Current);
            if (action >= 0) Choose(action);
            else if (Current == Beat.Trail && !assisting && !pip.IsMoving && Time.timeScale > 0)
                Walk(key,pad);
        }
    }

    void Walk(Keyboard key, Gamepad pad)
    {
        Vector2 input = pad == null ? Vector2.zero : pad.leftStick.ReadValue();
        if (pad != null && pad.dpad.IsPressed()) input = pad.dpad.ReadValue();
        if (key != null)
        {
            if (key.wKey.isPressed || key.upArrowKey.isPressed) input = Vector2.up;
            else if (key.sKey.isPressed || key.downArrowKey.isPressed) input = Vector2.down;
            else if (key.aKey.isPressed || key.leftArrowKey.isPressed) input = Vector2.left;
            else if (key.dKey.isPressed || key.rightArrowKey.isPressed) input = Vector2.right;
        }
        if (input.sqrMagnitude < .30f) return;
        var dir = Quaternion.Euler(0,sceneCamera.transform.eulerAngles.y,0) * new Vector3(input.x,0,input.y);
        pip.TryMove(Mathf.Abs(dir.x)>Mathf.Abs(dir.z)
            ? dir.x>0 ? GridPlayerMover.MoveDirection.Right : GridPlayerMover.MoveDirection.Left
            : dir.z>0 ? GridPlayerMover.MoveDirection.Up : GridPlayerMover.MoveDirection.Down);
    }

    void LateUpdate()
    {
        // Mum steps away from the cake through the open centre aisle.
        if (!InFantasy && (Current == Beat.Lights || Current == Beat.Crowd || (Current == Beat.Shift && Stress >= 70)))
        {
            Vector3 window = new(3,0,6);
            ParentActor.position = Vector3.MoveTowards(ParentActor.position,window,2f*Time.deltaTime);
            ParentActor.rotation = Quaternion.RotateTowards(ParentActor.rotation,
                ParentActor.position == window ? Quaternion.Euler(0,180,0) : Quaternion.identity, 420*Time.deltaTime);
        }
        bool raise = Current == Beat.Stone || Current == Beat.End || Current == Beat.Crowd;
        keepsake.Pose(InFantasy,raise,reducedMotion);
        Vector3 pos = pip.transform.position;
        if (Current == Beat.Trail)
        {
            Vector3 delta = pos - lastPosition;
            if (delta.sqrMagnitude > 0.000001f) pip.transform.rotation = Quaternion.LookRotation(delta);
            if (!pip.IsMoving && !assisting) CheckLanding();
        }
        lastPosition = pos;
    }

    void CheckLanding()
    {
        if (Current != Beat.Trail || pip.CurrentCell != NextLight) return;
        if (LitCount < Lights.Length)
        {
            LitCount++;
            Stress -= 15;
            Guide();
            return;
        }
        pip.transform.rotation = Quaternion.Euler(0,30,0);
        stage.FinishTrail();
        board.SetWalkable(GateB, true);
        lens.SetShot("reunion");
        Current = Beat.Invite;
    }

    Vector3Int NextLight => LitCount == Lights.Length ? Home : Lights[LitCount];

    void Guide()
    {
        stage.MarkTrail(LitCount);
        lens.AimAt(board.GetCellWorldPosition(NextLight) + Vector3.up * .57f);
    }

    // Both direct movement and the assist use the same grid and walk the same cells.
    IEnumerator Assist()
    {
        assisting = true;
        while (Current == Beat.Trail)
        {
            CheckLanding();
            if (Current != Beat.Trail) break;
            if (!GetComponent<AStarPathfinder>().TryFindPath(pip.CurrentCell, NextLight, route)) break;
            for (int i = 1; i < route.Count; i++)
            {
                Vector3Int d = route[i].GridPosition - pip.CurrentCell;
                var dir = d.x > 0 ? GridPlayerMover.MoveDirection.Right :
                    d.x < 0 ? GridPlayerMover.MoveDirection.Left :
                    d.z > 0 ? GridPlayerMover.MoveDirection.Up : GridPlayerMover.MoveDirection.Down;
                if (!pip.TryMove(dir)) { EndAssist(); yield break; }
                while (pip.IsMoving) yield return null;
            }
        }
        EndAssist();
    }

    void EndAssist()
    {
        assisting = false;
    }

    public void Choose(int option)
    {
        if (handledFrame == Time.frameCount || option < 0 || option > 2) return;
        if (option != 0 && Current != Beat.Invite) return;
        handledFrame = Time.frameCount;
        switch (Current)
        {
            case Beat.Cake:
                Stress += 15;
                Current = Beat.Lights;
                break;
            case Beat.Lights:
                Stress += 15;
                stage.DimLights(reducedMotion);
                Current = Beat.Crowd;
                break;
            case Beat.Crowd:
                Stress += 25;
                if (Stress >= 70) StartCoroutine(Shift(true));
                break;
            case Beat.Garden:
                Current = Beat.Trail;
                Guide();
                break;
            case Beat.Trail:
                if (!assisting && !pip.IsMoving) StartCoroutine(Assist());
                break;
            case Beat.Invite:
                if (option == 2) { Current = Beat.Wait; break; }
                nearby = option == 0;
                StartCoroutine(Approach());
                break;
            case Beat.Wait:
                Current = Beat.Invite;
                break;
            case Beat.Knock:
                if (Stress <= 35) StartCoroutine(Shift(false));
                break;
            case Beat.Answer:
                Current = Beat.Smile;
                break;
            case Beat.Smile:
                lens.SetShot("closing");
                Current = Beat.Stone;
                break;
            case Beat.Stone:
                Current = Beat.End;
                break;
            case Beat.End:
                SceneManager.LoadScene(gameObject.scene.name);
                break;
        }
    }

    IEnumerator Approach()
    {
        Vector3Int goal = nearby ? new Vector3Int(4,0,1) : new Vector3Int(5,0,3);
        if (!GetComponent<AStarPathfinder>().TryFindPath(board.WorldToCell(ParentActor.position), goal, route))
            yield break;
        Current = Beat.Approach;
        lens.SetShot("reunion");
        for (int i = 1; i < route.Count; i++)
        {
            var node = route[i];
            if (!node.IsWalkable || node.GridPosition == pip.CurrentCell)
            {
                Current = Beat.Invite;
                yield break;
            }
            Vector3 next = node.WorldPosition;
            ParentActor.LookAt(next);
            while (ParentActor.position != next)
            {
                ParentActor.position = Vector3.MoveTowards(ParentActor.position, next, 2.4f * Time.deltaTime);
                yield return null;
            }
        }
        ParentActor.LookAt(pip.transform);
        pip.transform.LookAt(ParentActor);
        lens.SetShot("reunion");
        stage.Knock();
        Current = Beat.Knock;
    }

    IEnumerator Shift(bool fantasy)
    {
        Current = Beat.Shift;
        if (fantasy && !reducedMotion)
        {
            lens.SetShot("shift");
            yield return new WaitForSecondsRealtime(.76f);
        }
        yield return Fade(1, .45f);
        if (fantasy)
        {
            ParentActor.position = new Vector3(3,0,6);
            ParentActor.LookAt(pip.transform);
        }
        SetWorld(fantasy);
        // Change the set and the hand together while the eyes are closed.
        lens.SetShot(fantasy ? "board" : "reunion", true);
        yield return Fade(0, .48f);
        Current = fantasy ? Beat.Garden : Beat.Answer;
    }

    IEnumerator Fade(float target, float seconds)
    {
        while (fade != target)
        {
            fade = reducedMotion ? target : Mathf.MoveTowards(fade, target, Time.unscaledDeltaTime / seconds);
            yield return null;
        }
    }

    void OnDestroy() => overlay?.Dispose();

    void OnGUI()
    {
        if (overlay == null) return;
        overlay.Draw(Current, LitCount, nearby, reducedMotion, assisting, fade);
    }
}
