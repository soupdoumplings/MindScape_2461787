# Pip’s Classroom

Choose **Pip’s Classroom** in MainMenu or open Assets/Scenes/Features/SchoolClassroom.unity and press Play. The scene covers the school assignment and Pip’s first drawing. The fantasy garden and later chapters are separate.

## Play

* Look from Pip’s seat by dragging the right mouse button or using the right stick.
* Press E, Space, Enter or gamepad South to advance. Click a caption button or select with 1, 2, 3 or gamepad South, West, North.
* Pick paper, pencil or Miss Vale. Ask for one step, point to a square or take a moment. There is no timer or wrong choice. Each route leads to a blue page and a drawing of home.
* M or left shoulder toggles reduced motion. The camera and drawing then change instantly.
* Replay clears the drawing. Escape or Start returns to the menu.

## Art

ArtSource/School/Classroom.blend is the editable classroom with packed textures. The walls, desks, teacher, classmates and chalk drawings are modelled in Blender. The seated view is rendered once as an 8192 × 4096 equirectangular image for Unity. The people are still silhouettes. FaceInk marks faces angled toward Pip. The pencil, paper and drawing are separate realtime objects in SchoolDesk.

Keep the camera at the original seat. Moving it or a figure in Blender requires rendering a new panorama and updating the corresponding face positions in SchoolDesk. The source uses the Poly Haven wood, plaster, wall clock and Shivapuri terrain listed in [Kalpana credits](../Assets/StreamingAssets/KalpanaCredits.txt). The chalk lettering is converted to geometry.

## Repeatable test

With the project closed, run this from the project root in PowerShell.

~~~powershell
& "C:\Program Files\Unity\Hub\Editor\6000.6.0f1\Editor\Unity.exe" -batchmode -projectPath "$PWD" -executeMethod SchoolPlayCheck.Run -logFile "$PWD\Logs\SchoolCheck.log"
~~~

Check for [School] PASS. The test invokes the menu button, checks the classroom and face materials, sends virtual keyboard and gamepad events and exercises nine choice combinations through the lesson methods. Camera captures omit the dialogue overlay. Verify mouse clicks and physical devices manually.
