# CS464 Assignment 05 - Light It, Animate It, Run It Well

**Name:** Muhammad Abdullah
**Roll number:** BSCS25132
**Course:** CS464 - Game Development
**Unity version:** 6000.3.24f1 (Unity 6.3), Universal Render Pipeline
**Repo:** https://github.com/MAbdullah-BSCS25132/CS464-A5-BSCS25132

## Gameplay Video

https://drive.google.com/file/d/150fpS3EcVODEPrPUkGA5y6GqU1W0yRcQ/view?usp=sharing

## About the Project

This is the polish assignment on top of my Assignment 04 game. The game has five levels (Level01 to Level05) where the player controls a ball, collects coins and avoids hazards. In this assignment I did not add new levels. I made the game look better, feel better and run better.

## What I Did

### 1. Lighting and Sky for Each Level

Every level now has its own mood. The script `LevelLighting.cs` runs when the level loads. It finds the Directional Light and sets the sun colour, sun brightness, ambient light and fog for that level. Each level also has its own skybox material.

| Level | Mood | Sun | Fog |
|-------|------|-----|-----|
| Level01 | Morning | Warm and bright | None |
| Level02 | Late afternoon | Orange and softer | Light |
| Level03 | Night | Dark blue and dim | Medium |
| Level04 | Ice cavern | Cold blue | Heavy |
| Level05 | Storm | Grey and dim | Heaviest |

The ambient mode is set to Flat in the script, because with Skybox mode the ambient colour is ignored.

I also placed a lamp (a Point Light) in every level, so the dark levels still have some warm light around the lamps. The lamps do not cast shadows, to keep the game fast.

**Screenshots**

| Level 1 | Level 2 | Level 3 | Level 4 | Level 5 |
|---------|---------|---------|---------|---------|
| ![Level 1](Docs/level-1.png) | ![Level 2](Docs/level-2.png) | ![Level 3](Docs/level-3.png) | ![Level 4](Docs/level-4.png) | ![Level 5](Docs/level-5.png) |

### 2. Door with Animator and Animation Events

Level01 has a wooden door. It works with an Animator Controller (`Door.controller`) and two clips, `Door_Open` and `Door_Close`.

- The controller has one bool parameter called `Open`. The parameter name is hashed once with `Animator.StringToHash`.
- `Door.SetOpen(bool)` is the only place that writes the parameter.
- The player opens the door by pressing **E** when the ball is within 3 units of the door.
- The door closes by itself 1.5 seconds after the player walks away.
- The door sound is played by an **Animation Event** inside each clip. It calls `DoorSound("door-open")` at 0.02 s in the open clip and `DoorSound("door-shut")` at 0.58 s in the close clip. So the sound is always in sync with the movement.

### 3. Pickup Spin and Bob

`PickupSpin.cs` is on the gold, red and blue coin prefabs. Each coin spins at 90 degrees per second and moves up and down with a sine wave. Each coin starts at a different phase (based on its position), so a row of coins does not move all together.

### 4. Object Pooling for Coins

Before this, every gold coin was created with `Instantiate` and removed with `Destroy`. This makes garbage and can cause small freezes.

Now `CoinPool.cs` creates 12 coins at the start and keeps them in a stack.

- `CoinSpawner` takes a coin from the pool with `Rent(position, rotation)`.
- When the ball touches a coin, `BallController` gives it back with `Return(coin)`.
- If the pool is empty, it makes one more coin, so the game never runs out.

### 5. FrameStats Overlay

`FrameStats.cs` is a small text on the screen (Development Build) that shows:

- Frame time in milliseconds (average, and the worst frame in the last 0.25 s)
- Number of batches
- GC memory allocated in that frame

It uses `ProfilerRecorder`, and it updates the text only 4 times per second so the counter itself does not create garbage.

**Before and after pooling** (Level01, Development Build):

| | Frame time | Worst frame | Batches | GC per frame |
|---|-----------|-------------|---------|--------------|
| Before (`Docs/build-framestats-before.png`) | 51.9 ms | 1529.6 ms | 118 | 64 B |
| After (`Docs/build-framestats.png`) | 7.4 ms | 20.7 ms | 128 | 0 B |

![Before pooling](Docs/build-framestats-before.png)

![After pooling](Docs/build-framestats.png)

What I understood from this: the game is much smoother and creates no garbage after pooling. The batch count is almost the same, because pooling does not change how many objects are drawn, it only stops creating and destroying them. The very big worst frame in the "before" picture is most likely a one-time spike from the start of the level.

### 6. Level Intro with Coroutines

When a level starts, it does not just appear. `LevelLighting.cs` runs two coroutines:

- `SunRise` - the sun starts at zero brightness and rises smoothly to the level's brightness in 1.5 seconds. It waits one frame at a time with `yield return null`, so the player can move during the intro.
- `OpenDoor` - in Level01, after 0.9 seconds the door opens by itself, using the same `SetOpen(true)` method that the E key uses. Levels without a door skip this.

## Controls

- Move the ball: same controls as Assignment 04
- **E** - open the door in Level01 (stand near it)

## Project Structure

```
Assets/
  ASM - 05 things/
    Scripts/        all game scripts (LevelLighting, Door, PickupSpin, CoinPool, FrameStats ...)
    Prefabs/        enemies, hazards, bounce pad, power up
    Coin Prefabs/   gold, red and blue coin
    Materials/      Textures/   Sounds Effects/   skybox materials
  Animation/        Door.controller, Door_Open.anim, Door_Close.anim
  Scenes/           Level01 ... Level05
Docs/               screenshots used in this README
```

## How to Run

1. Open the project in Unity 6000.3.24f1 (Unity Hub will ask to use this version).
2. Open `Assets/Scenes/Level01.unity` and press Play.
3. To see FrameStats, make a **Development Build** (File > Build Profiles, tick Development Build) and run it.

## Notes

- Red coins and blue coins are still created with `Instantiate` and `Destroy`. Only the gold coin is pooled, because it is the one that is spawned all the time.
- The FrameStats overlay and the door are only in Level01.
