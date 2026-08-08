# Neon Breach - TPS prototype

Playable third-person shooter vertical slice created from the supplied technical specification. It is intentionally self-contained: the level, UI, enemies, minimap and simple geometric visuals are created at runtime, so the project opens without models, sound packs or other external assets.

## Open in Unity

1. Start **Unity Hub** and click **Add / Open**.
2. Select this `TPS_Prototype_Unity6000` folder.
3. Select editor **Unity 6000.4.9f1** when Hub asks for a version.
4. Wait for Package Manager to resolve `Input System` and `UGUI` the first time.
5. Open `Assets/Scenes/Main.unity`. The three zone preview is visible in Scene view immediately. Press Play to start the interactive level; the build scene is set automatically by `BuildSettingsInstaller`.

## Controls

| Action | Control |
| --- | --- |
| Start / continue | Enter |
| Move / sprint / jump | WASD / Left Shift / Space |
| Orbit camera / ADS | Mouse / right mouse button |
| Fire | Left mouse button |
| Reload | R |
| Select weapon | 1-6 |
| Pause | Escape |

## Gameplay

Eliminate six enemies, collect keycards to open the two gates, then reach the green evacuation beacon in zone 3. Weapons: pistol, automatic rifle, shotgun, grenade launcher, railgun and melee attack. Pick up health, ammo and keycards. The HUD contains health, weapon information, objective and a live RenderTexture minimap.

## Architecture and patterns

| Pattern | Files | Purpose |
| --- | --- | --- |
| State Machine | `Enemies/IEnemyState.cs`, `EnemyPatrolState.cs`, `EnemyCombatState.cs`, `EnemyChaseState.cs`, `EnemyAttackState.cs`, `EnemyDeadState.cs` | Separate behaviour states for two enemy archetypes. |
| Observer | `Health.cs`, `GameHud.cs`, `GameFlow.cs` | Health and weapon state notify HUD/game flow through C# events. |
| Strategy | `Weapons/WeaponController.cs` | Six distinct fire behaviours: hitscan, cone, explosive projectile, piercing beam and melee. |
| Command-like input boundary | `PlayerController.cs`, `WeaponController.cs` | New Input System is read only at player/weapon boundaries. |
| Coroutine async flows | `WeaponController.cs`, `EnemyBrain.cs`, `SlidingDoor.cs` | Reload, enemy attack wind-up and animated door opening are cancellable with object lifetime. |

## Scope notes

The original course brief requires third-party Extenject, DOTween and UniTask packages, Cinemachine, authored animations and a full audio mixer. They are not bundled in this portable project because it must open from a clean folder without downloading non-Unity assets. The code uses Unity-only equivalents (coroutines, a custom third-person camera and animated interpolation) and leaves clear subsystem boundaries for adding those packages later.

## Folder structure

`Assets/_Project/Scripts` is split into Core, Player, Weapons, Enemies, Level and UI. No scene object needs manual setup: `GameBootstrap` creates the playable sample after the scene starts.
