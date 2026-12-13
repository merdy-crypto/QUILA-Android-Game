# AQUILA — Roman Fantasy RTS (Unity 6)

AQUILA is a playable 3D RTS foundation for Android: two fortresses, destructible walls, troop recruitment, squad deployment, formations, towers, waves, resource income and victory/defeat conditions.

## Status (important)
This is a **source project / playable prototype foundation**, not a finished AAA game or a signed APK. It uses Unity primitives for placeholder visuals. High-end character/fortress models, animation, VFX, audio, advanced navigation, multiplayer, save system, device profiling and final balancing still require production work and testing in Unity on Android.

## Open in Unity
1. Install Unity Hub on a computer (Unity Editor is not supported as a normal workflow on Android phones).
2. Install Unity **6000.0 LTS** with Android Build Support, Android SDK & NDK Tools and OpenJDK.
3. Open this folder as a Unity project.
4. In Unity, use **Tools → AQUILA → Create Playable Arena Scene** (the editor helper creates and saves the starter scene).
5. Open `Assets/Scenes/AquilaArena.unity` and press Play. The bootstrap creates the arena, bases, walls, towers, units and a minimal HUD at runtime.
6. For Android: switch platform to Android, set package ID `com.aquila.studios.rts`, choose IL2CPP/ARM64, then Build.

## Controls
- Tap/click a unit to select it.
- Use HUD buttons to recruit infantry/archers, deploy reserves, retreat, or choose a formation.
- Units automatically engage nearby enemies, walls and the enemy core.

## Core systems
- `AquilaGameBootstrap`: runtime arena and HUD creation. `Assets/AQUILA/Editor/AquilaSceneCreator.cs`: one-click starter scene creation.
- `AquilaUnit`: unit health, movement, combat, retreat and target selection.
- `AquilaBase` / `AquilaWall`: base core and destructible defenses.
- `AquilaRecruitment`: gold, reserve roster, squads and deployment.
- `AquilaFormationController`: line, phalanx, column and wedge formations.
- `AquilaDefenseTower`: automated defensive fire.
- `AquilaWaveSpawner`: escalating enemy waves.
- `AquilaGameManager`: match state and win/loss handling.

## Android performance targets
Start with URP, baked lighting, low-poly meshes, GPU instancing, pooled projectiles/VFX, capped active unit counts and scalable quality settings. Profile on the actual target phone; no performance claim is made before device testing.

## What is included
The ZIP contains the Unity project source, runtime systems, editor scene-creation helper, package manifest and Android setup notes. It does not contain commercial-quality 3D character/architecture assets or an APK. The visual style in this first playable build is intentionally placeholder geometry; replacing it with original art and animations is the next production milestone.
