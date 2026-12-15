# Data-Flow Diagram

Client-side architecture map for PickUp (Project Birch), covering the game state
machine, the leaderboard workflow, and the client-to-API data contract. Closes
issue #3. `DESIGN.md` remains the source of truth for gameplay rules and the
payload shape; this document visualizes them.

## 1. GameManager State Machine

Gameplay states and transitions per DESIGN.md. `Esc` opens the pause menu
during a run. A run ends in a win (all items found) or a loss (timer runs out),
and both endings trigger score submission (see section 2).

```mermaid
stateDiagram-v2
    [*] --> MainMenu
    MainMenu --> Playing: Start run
    Playing --> Paused: Esc
    Paused --> Playing: Resume
    Playing --> Win: All items found
    Playing --> Lose: Timer runs out
    Win --> MainMenu: Continue / restart
    Lose --> MainMenu: Continue / restart
```

## 2. Leaderboard Workflow

Score submission is automatic on game over (win or loss). The leaderboard layer
sits behind an `ILeaderboardService` interface (Phase 3) with a mock
implementation for offline and dev play, so the game stays playable without a
network connection.

```mermaid
sequenceDiagram
    participant GM as GameManager
    participant LB as Leaderboard Service
    participant API as Cloud Leaderboard API
    participant UI as Score UI

    GM->>LB: Run over (win or lose)
    LB->>LB: Build score payload
    LB->>API: POST score payload
    alt Submission succeeds
        API-->>LB: Acknowledged
    else Offline or failure
        LB->>LB: Fall back to mock / skip submit
    end
    LB->>API: GET top scores
    API-->>UI: Render leaderboard
```

## 3. Client-to-API Data Contract

Score payload as defined in DESIGN.md section 3. Endpoints, auth model, and
offline behavior are documented in DESIGN.md when the Phase 3 contract is
finalized.

| Field | Type | Description |
| --- | --- | --- |
| `player_id` | string | Identifies the player submitting the score. |
| `score` | number | Points earned in the run. |
| `completion_time_seconds` | number | Run duration in seconds (float). |
| `timestamp` | string | Submission time, ISO-8601. |

Example payload:

```json
{
  "player_id": "player-0001",
  "score": 1250,
  "completion_time_seconds": 84.5,
  "timestamp": "2026-12-14T17:30:00Z"
}
```