# Kalpana | Pip’s Birthday

[Open the scene](../Assets/Scenes/Features/WorldShiftTest.unity) and press Play. See the [controls and test procedure](BirthdayDemo.md) and [asset credits](../Assets/StreamingAssets/KalpanaCredits.txt).

## Reality

Pip stays at the table. BirthdayStage blends the kitchen panoramas as the light drops. The view through the window uses the Shivapuri ridge in Nepal. A depth mesh hides the part of Mum behind the table. The room is designed for looking around from a fixed eye position. Moving the camera through the room would require a 3D set and new occlusion geometry.

Mum is a rigged 3D silhouette. Her model has a blank head and no face texture. BirthdayActor anchors a purple cross to the head, faces it toward the camera and hides it from behind. Silhouette.shader handles the edge lighting independently of the ink. The model stays anonymous if the overlay is hidden.

BirthdayKeepsake raises Pip’s textured hand with the stone. The hand uses a resized and reshaped generic model with fixed finger positions. Pip’s human body casts shadows only.

## Fantasy

Ember the fox is the only guide. BirthdayDemo switches the active actor and hand when the world changes. The guide has a new rig with procedural steps, breathing, tail motion and ear movement. The original spaniel prefab still provides Pip’s shadow. BirthdayShore places the boat, lanterns, flowers, ferns and trees. The 7 by 7 grid controls movement.

## Editing

The active FBX files, textures and shaders are under Assets/Resources/Kalpana. Keep joint names and material names intact when reimporting. Guide and Mum need their skeletons. The art pack contains separate GLBs and editable Blender lighting studies. The purple ink and the character motion are applied in Unity. Keep KalpanaCredits.txt with distributions and retain the hand adaptation’s share alike licence.
