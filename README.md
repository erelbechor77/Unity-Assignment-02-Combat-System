# Assignment 02 - Combat System

Unity 6000.3.27f1 (2D URP). Open the scene **Assets/Scenes/CombatScene.unity** and press Play.

## Controls
- **A / D** - walk left / right
- **Left mouse click** - punch
- Click once inside the Game view after pressing Play so it gets the keyboard and mouse.

## How it works
- **Player** (`Scripts/Player/Player.cs`) - 100 health. The Punch animation turns on the `PunchHitbox`
  collider (in front of the fist) only during the hit frames; it deals 50 damage (`PunchHitbox.cs`).
- **Enemy** (`Scripts/Enemy/Enemy.cs`) - 100 health. Chases the player, and when the player is inside its
  range (`EnemyAttackRange`, OnTriggerEnter2D / OnTriggerExit2D) it punches, waiting 2 seconds between attacks
  (coroutine `AttackLoop`). Its damage also comes only from a fist collider inside its Punch animation
  (`EnemyPunchHitbox`). Getting hurt cancels the attack coroutine and resets its timer.
  Animations: Idle, Punch, Hurt, Die (falls and stays on the ground).
- **Enemy types** - Prefab Variants of `Enemy_Base`: `Enemy_Normal` (30 damage) and `Enemy_Strong`
  (60 damage, tinted green). `EnemySpawner` picks one at random and spawns it at `SpawnPoint`.
- **Health** (`Scripts/Core/Health.cs`) - one script for both; logs every change, never below 0.
- **GameManager** (`Scripts/Core/GameManager.cs`) - Singleton; shows "You Won" / "You Lose" centered on the
  screen (anchors 0.5 / 0.5, Canvas Scaler "Scale With Screen Size").
- **Bonus** - after dying the enemy blinks for 1 second and disappears (coroutine `BlinkAndDisappear`).
- Extra: a health bar with "current / max" above each character (`Scripts/UI/HealthBar.cs`).

## Project structure
| Folder | Content |
| --- | --- |
| `Assets/Scripts/Core` | `Health`, `GameManager`, `Tags`, `AnimationNames`, `UtilityFunctions` |
| `Assets/Scripts/Player` | `Player`, `PunchHitbox` |
| `Assets/Scripts/Enemy` | `Enemy`, `EnemyAttackRange`, `EnemyPunchHitbox`, `EnemySpawner` |
| `Assets/Scripts/UI` | `HealthBar` |
| `Assets/Animations` | Player and Enemy clips + Animator Controllers |
| `Assets/Prefabs` | `Player`, `Enemy_Base`, `Enemy_Normal`, `Enemy_Strong` |
| `Assets/Scenes` | `CombatScene` |
| `Assets/Art` | `WhiteSquare` (ground and health bars) |
| `Assets/ThirdParty` | Asset Store packages |

Tags and animator names are kept as constants in `Tags.cs` and `AnimationNames.cs` (no hard-coded strings),
all values are exposed in the Inspector, and every Inspector reference is null-checked.

## Assets (Unity Asset Store, free)
- Player: **Axel - Pixel Character** by Rocketshift Studio
- Enemy: **Nova Dynamic Star Boy Player Sprites** by NovaDevs
  (its Death animation removes the body, so the enemy's Die animation was made with keyframes from the Hurt frames)
