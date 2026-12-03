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
  - The Punch animation turns on the PunchHitbox collider (in front of the fist) only during
    the hit frames. The hit deals 50 damage (PunchHitbox.cs).

Enemy (Scripts/Enemy/Enemy.cs)
  - 100 health. Moves toward the player; when the player is inside its range
    (EnemyAttackRange - OnTriggerEnter2D / OnTriggerExit2D) it attacks.
  - Waits 2 seconds between attacks (coroutine AttackLoop) and resumes chasing if the player leaves.
  - Its damage also comes only from a fist collider inside its Punch animation (EnemyPunchHitbox).
  - Animations: Idle, Punch, Hurt, Die. When dead it falls and stays on the ground.
  - Getting hurt cancels the attack coroutine and resets its timer; it can't attack while hurt or dead.
  - Spawns at the SpawnPoint object in the scene (EnemySpawner).

Enemy types (Prefab Variants of Enemy_Base, one is picked at random when the game starts)
  - Enemy_Normal: 30 damage per attack
  - Enemy_Strong: 60 damage per attack, tinted green

Health (Scripts/Core/Health.cs)
  - One script for the player and the enemy. Logs every change and never goes below 0.

UI
  - GameManager (Singleton) shows "You Won" / "You Lose" centered on the screen
    (anchors and pivot 0.5 / 0.5, Canvas Scaler "Scale With Screen Size").
  - Extra: a health bar with "current / max" above each character (Scripts/UI/HealthBar.cs).

Bonus
  - After dying, the enemy blinks for 1 second and disappears (coroutine BlinkAndDisappear).

GOOD PRACTICE
-------------
  - Tags and animator names are constants in Tags.cs and AnimationNames.cs (no hard-coded strings).
  - All values are exposed in the Inspector.
  - Every Inspector reference is null-checked, and values out of range are checked.
  - The code is split into short functions and separate scripts.

PROJECT STRUCTURE
-----------------
Assets/Scripts/Core      Health, GameManager, Tags, AnimationNames, UtilityFunctions
Assets/Scripts/Player    Player, PunchHitbox
Assets/Scripts/Enemy     Enemy, EnemyAttackRange, EnemyPunchHitbox, EnemySpawner
Assets/Scripts/UI        HealthBar
Assets/Animations        Player and Enemy animation clips + Animator Controllers
Assets/Prefabs           Player, Enemy_Base, Enemy_Normal, Enemy_Strong
Assets/Scenes            Assignment_02
Assets/Art               WhiteSquare (ground and health bars)
Assets/ThirdParty        Asset Store packages

ASSETS (Unity Asset Store, free)
--------------------------------
Player: "Axel - Pixel Character" by Rocketshift Studio
Enemy:  "Nova Dynamic Star Boy Player Sprites" by NovaDevs
        (its Death animation removes the body, so the enemy's Die animation was made
         with keyframes from the Hurt frames)
