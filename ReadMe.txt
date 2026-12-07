ASSIGNMENT 02 - COMBAT SYSTEM
=============================

Unity 6000.3.27f1 (2D URP)
Scene: Assets/Scenes/Assignment_02.unity  - open it and press Play.

CONTROLS
--------
A / D               walk left / right
Left mouse click    punch
(Click once inside the Game view after pressing Play so it gets the keyboard and mouse.)

WHAT WAS DONE
-------------
Player (Scripts/Player/Player.cs)
  - 100 health, walks, punches on left click.
  - The Punch animation turns on the fist collider (PunchHitbox) only during the hit frames.
    One punch deals 50 damage and can hit only once.

Enemy (Scripts/Enemy/Enemy.cs + EnemyAttack.cs)
  - 100 health. Moves toward the player; when the player is inside its range
    (EnemyAttackRange - OnTriggerEnter2D / OnTriggerExit2D) it attacks (EnemyAttack).
  - Waits 2 seconds between attacks (coroutine AttackLoop + a cooldown timer with Time.deltaTime)
    and resumes chasing if the player leaves the range.
  - Its damage also comes only from a fist collider inside its Punch animation (PunchHitbox).
  - Animations: Idle, Punch, Hurt, Die. When dead it falls and stays on the ground.
  - Getting hurt cancels the attack coroutine and resets its timer; it can't attack while hurt or dead.
  - Spawns at the SpawnPoint object in the scene (EnemySpawner).

Enemy types (Prefab Variants of Enemy_Base, one is picked at random when the game starts)
  - Enemy_Normal: 30 damage per attack
  - Enemy_Strong: 60 damage per attack (overrides the fist PunchHitbox damage), tinted green

Health (Scripts/Core/Health.cs)
  - One script for the player and the enemy. Logs every change and never goes below 0.

UI
  - GameManager (Singleton) shows "You Won" / "You Lose" centered on the screen
    (anchors and pivot 0.5 / 0.5, Canvas Scaler "Scale With Screen Size"),
    on a dark ResultPanel that covers the whole screen.
  - Extra: a health bar with "current / max" above each character (Scripts/UI/HealthBar.cs);
    the player's bar turns green -> yellow -> red.
  - Extra: a short color flash when a character is hit (Scripts/Core/DamageFlash.cs).

Bonus
  - After dying, the enemy blinks for 1 second and disappears (coroutine BlinkAndDisappear).

DESIGN DECISIONS
----------------
  - While chasing, the enemy plays Idle: the assignment says "when the enemy is not attacking,
    hurt, or dying -> play idle animation".
  - The enemy's Die animation was made with keyframes (Hurt frames + falling rotation), because
    the Asset Store "Death" animation removes the body and the enemy must stay on the ground.
  - Attack timer: at least 2 seconds always pass between two attacks. Getting hurt restarts the
    2 seconds (after the Hurt animation). Leaving the range does not restart it - it keeps counting.
  - One PunchHitbox script is used by both fists, so the same code is not written twice.
  - Invisible walls (Environment/Boundaries: LeftWall, RightWall - BoxCollider2D) keep the
    player inside the screen. The game is made for a 16:9 screen (as the lecturer asked),
    so the walls are placed at the 16:9 screen edges.
  - UI: Canvas Scaler "Scale With Screen Size" with reference resolution 1920 x 1080, and the
    result text uses anchors (0.5 / 0.5), so it stays centered and proportional on any screen size.
  - Sorting Layers: Background (ground) -> Characters -> UI (health bars), so the draw order
    does not depend on numbers only.
  - The enemy's health bar is a bit higher than the player's, so the bars never cover each other.
  - Pixel-art sprites are imported with Filter Mode Point and Compression None (sharp pixels).

GOOD PRACTICE
-------------
  - Tags, animator names and the animator layer are constants (Tags.cs, AnimationNames.cs).
  - All values are exposed in the Inspector.
  - Every Inspector reference is null-checked, and values out of range are checked.
  - Repeated code is in shared functions (UtilityFunctions: IsAnimationFinished, PlayAnimation,
    FaceDirection, NotNegative) and the code is split into short functions and separate scripts.

PROJECT STRUCTURE
-----------------
Hierarchy:  Main Camera | Managers (GameManager, EnemySpawner) | Environment (light, ground,
            SpawnPoint, Boundaries) | Characters (Player) | UI (Canvas)

Assets/Scripts/Core      Health, GameManager, PunchHitbox, DamageFlash, Tags, AnimationNames, UtilityFunctions
Assets/Scripts/Player    Player
Assets/Scripts/Enemy     Enemy, EnemyAttack, EnemyAttackRange, EnemySpawner
Assets/Scripts/UI        HealthBar
Assets/Animations        Player and Enemy animation clips + Animator Controllers
Assets/Prefabs           Player, Enemy_Base, Enemy_Normal, Enemy_Strong
Assets/Scenes            Assignment_02
Assets/Art               WhiteSquare (ground and health bars)
Assets/ThirdParty        Asset Store sprites (only the ones the animations use)

ASSETS (Unity Asset Store, free)
--------------------------------
Player: "Axel - Pixel Character" by Rocketshift Studio
Enemy:  "Nova Dynamic Star Boy Player Sprites" by NovaDevs
