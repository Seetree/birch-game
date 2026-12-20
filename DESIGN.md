# Game Design Document (v1.0)

## 1. Overview & Core Loop
* **Core Loop:** Player spawns into map and looks for hidden items
* **Win Condition:** All items are found
* **Loss Condition:** Time runs out
* **Item placement:** collectibles scatter to random spots inside the arena on
  each run start and restart, keeping a clear zone around the spawn point and
  a minimum spacing between items.
* **Pickup gating:** items only register while a run is in progress; touching
  one in the menu or after an ending does nothing.
* **Pre-run lock:** the player cannot move until a run starts; Enter begins
  the run from the spawn point.
* **Perspective:** 3D low-angle top-down view (owner decision, 2026-12-12)

## 2. Controls & Platform Target
* **Target Platform:** PC (Windows 11 64-bit)
* **Minimum system requirements** (owner decision, 2026-12-20):
  * OS: Windows 11 64-bit
  * CPU: quad-core class, Ryzen 5 / Core i5 generation or newer
  * GPU: DirectX 11 class with 2 GB VRAM or more (roughly GTX 1050 Ti /
    RX 560 or newer)
  * RAM: 8 GB
  * Disk: about 2 GB free
  * Performance target: 1080p at 60 fps on minimum spec; feedback, VFX, and
    tuning budgets are set against it
* **Input Bindings:**
  * `WASD` / Arrow Keys: Player Movement
  * `Spacebar`: Action / Jump
  * `Esc`: Pause Menu

## 3. Cloud Leaderboard Spec
* **Trigger Events:** Submitted automatically upon game over or level completion.
* **API Payload Structure:**
  ```json
  {
    "player_id": "string",
    "score": 0,
    "completion_time_seconds": 0.0,
    "timestamp": "ISO-8601 string"
  }
  ```

## 4. Game States
* **States:** Menu, Playing, Paused, Won, Lost. A central GameManager owns all
  transitions; illegal moves (pausing from the menu, losing after a win) are
  ignored.
* **Menu:** shown on launch; Enter starts a run.
* **Playing:** the run ticks; Esc pauses.
* **Paused:** time freezes; Esc resumes.
* **Won / Lost:** ending screens; Enter restarts in place with items
  re-enabled and the timer reset.

## 5. Not planned at this time
Not planned at this time, but possible to revisit later as experimental features:
* **Local multiplayer / co-op**
* **Mobile touch controls**
* **Character customization**
