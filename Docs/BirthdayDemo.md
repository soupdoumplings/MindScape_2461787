# Pip's Birthday

Choose **Pip's Birthday** in MainMenu or open [WorldShiftTest](../Assets/Scenes/Features/WorldShiftTest.unity) and press Play. The birthday demo is a single scene. It builds its scenery at runtime and keeps the camera at Pip's eye height of 1.1 metres throughout.

## Controls

| Action | Keyboard or mouse | Gamepad |
| --- | --- | --- |
| Look around | Hold the right mouse button and drag | Right stick |
| Advance, accept or use Guide me | E, Space, Enter or click the caption button | South button |
| Walk in the garden | WASD or arrows | D pad or left stick |
| Invite Ember beside Pip | E | South |
| Ask for distance | 2 | West |
| Ask for time alone | 3 | North |
| Toggle reduced motion | M | Left shoulder |
| Return to menu | Esc | Start |

## Play through

1. Look at the cake and Mum’s silhouette. Her face is obscured by two purple brush strokes. Advance the conversation. The lights go down before Pip expects them to. Choose **Close my eyes**. Pip keeps the blue stone, but his hand becomes a paw and the room becomes a garden.
2. Choose **Start**. Walk to each floating diamond, then back to the last light at home. Movement picks the nearest cardinal direction relative to the view. Hold to repeat or tap for a single step. The camera guides you toward each new light until you look around. **Guide me** walks the remaining route with A*.
3. Choose **A minute alone**. Ember the fox waits across the garden. When ready, choose **Beside me** or **A little further**. She walks through the opening at (5,4).
4. Answer the two taps. Mum takes Ember's place at the distance you chose. Look at the stone in Pip's hand as the last lines play. Replay to compare the other route.

## Scope

The kitchen conversation is stationary. The garden walk uses the shared 7 by 7 grid. Story events raise stress to 75, triggering the shift at 70. Each of three lights lowers it by 15. The return requires both an invitation and stress at or below 35. The eyelid transition is scripted. No webcam or microphone is used. Reduced motion makes transitions instant and removes hand sway. Dialogue is text only. Two quiet knocks have a matching caption. Ember follows the route with procedural joint animation. Mum appears only in the kitchen. The rest of the project keeps its existing cameras. See [art sources](BirthdayArt.md).

## Repeatable check

With the project closed, run the following in PowerShell from its root. The check exits the test editor automatically.

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.6.0f1\Editor\Unity.exe" -batchmode -force-d3d11 -projectPath "$PWD" -executeMethod BirthdayPlayCheck.Run -logFile "$PWD\Logs\BirthdayTest.log"
```

Look for [Birthday] PASS and a clean exit. The check sends virtual keyboard and gamepad events to advance the opening line and walk forward. It uses story and movement methods for the remaining steps. It checks the first person anchor, the silhouette shader, face ink, the fox rig, lanterns, blocked cake cell, waiting, both invitation distances, route costs, replay and return. Test physical controls separately.
