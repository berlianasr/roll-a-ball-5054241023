# Roll-a-Ball

Unity 3D beginner project based on Unity Learn's [Roll-a-Ball course](https://learn.unity.com/course/roll-a-ball).

## Play

- Move with **WASD** or the **arrow keys**.
- Hold **Shift** to sprint (custom modification).
- Press **Space** to dash in your movement direction (3-second cooldown).
- Collect all 10 energy orbs within **90 seconds** and avoid the NavMesh chaser.
- Press **R** to restart after a win, capture, or timeout.

## Project contents

The Unity Editor builder in `AgentScripts/BuildRollABall.cs` creates the playable scene, arena materials, collectible set, timed HUD, and baked navigation surface. Run it from the Unity CLI after opening this project:

```text
unity command script run --file AgentScripts/BuildRollABall.cs --entry BuildRollABall.All
```

The course topics represented here are scene setup, Rigidbody movement, camera follow, play area, collectibles and trigger collisions, score/win UI, AI Navigation, and building the game. The Time Attack mode adds a countdown, dash mechanic, timeout, and quick restart.

## Build

Open `Assets/Scenes/RollABall.unity` in Unity 6.6 or newer, then use **File > Build Profiles** to build for your platform. The scene is added to Build Settings by the builder.
