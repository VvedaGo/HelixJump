# HelixJump

A small Unity game where you rotate a tower to guide a bouncing ball through the gaps.

## Run locally

1. Open the `HelixJump/` project folder in **Unity 2020.1.17f1**.
2. Open `Assets/Scenes/SampleScene.unity` and press **Play**. The scene is also enabled in Build Settings.
3. Rotate with a horizontal swipe or mouse drag. On desktop, **A/D** and the arrow keys also work. Use **R** or **Play again** to restart.

## Gameplay and code

- The tower builds the spawn, eight intermediate floors and the finish from prefabs. The floor count, spacing and rotation speed are configurable on the scene's **Tower** object.
- The ball preserves horizontal velocity while bouncing. Floor progress is counted once per floor, each cleared floor breaks once, and hitting the finish after clearing the floors ends the run.
- The run controller coordinates play, win, loss and restart. `RunProgress` contains engine-independent state and `RunHud` presents it. Camera tracking, tower input and physics, and platform effects are separate components.

## Verify

- In Unity, open **Window → General → Test Runner → EditMode** and run `HelixJump.EditModeTests`.
- In Play Mode, confirm the ball spawns and bounces on the start, the HUD begins at 0/8, and swipe/drag/keys rotate the tower. Drop through a gap and verify one progress increment and one debris effect. Clear the final floor and land on the finish; confirm the ball and tower stop, then try both restart controls. For the loss case, temporarily disable the finish colliders while playing, and confirm a fall below the tower shows **Try again**.
- For a build, verify controls on the destination platform. The existing project uses the legacy Input Manager.

The original repository contains tracked Unity cache and IDE files. The root ignore rules stop new generated files from being added; existing tracked cache files are not removed by this change. If Unity reports stale imports, clear the local `Library` cache and reopen the project.
