# Roadmap

The plan of record for the PickUp (Project Birch) game app. Releases are sequential
milestones; the work inside a milestone runs as parallel workstreams so two agents
can build without waiting on each other. This is a plan, not a promise: reorders
and promotions need owner approval.

Scope note: this roadmap covers the game app in this repo only. The web dashboard
lives in the separate birch-frontend repo (owner: tonyjly). The only surface shared
between the two is the leaderboard API contract, handled in Phase 3. A backend repo
for leaderboard endpoints may be created later; until then the contract is defined
in DESIGN.md.

Versioning: semantic versioning (MAJOR.MINOR.PATCH). The version lives in the
VERSION file at the repo root as the single source of truth (Unity adaptation of
the cross-repo Directory.Build.props policy). Each release tag gets a git tag, a
CHANGELOG entry, and a GitHub Release once the first tag lands.

## How work is organized

- **Milestones.** Phases map to releases (v0.1.0, v0.2.0, and so on). A release
  ships when its workstreams land; releases stay in order.
- **Workstreams.** Each open phase lists workstreams with an owner surface: the
  files that stream may edit. Two agents work in parallel by taking different
  streams; the owner surfaces keep pull requests mergeable. Each workstream
  links a GitHub Issue holding acceptance criteria, dependencies, and the
  decision log; ROADMAP.md stays the board and status flips only in the
  completing pull request.
- **Parallel rules.** Branch off main, keep pull request file sets disjoint,
  change the scene only through PrototypeSceneBuilder (the stream that changes
  the builder commits the rebuilt scene), and stack pull requests only when the
  maintainer orders the merges. The full rules live in AGENTS.md.
- **Idea pool.** Major new scope is proposed as a GitHub Issue labeled `idea`,
  triaged by the owner, and enters this roadmap as a workstream only when
  promoted, typically after the current milestone completes. In-scope additions
  that conflict with nothing may ship inline, including hooks and abstract seams;
  anything release-visible or cross-cutting graduates to the pool instead.
- **Dependency over phase.** A stream starts when its contract or seam merges,
  not when its phase completes. The release tag still waits for the phase's
  last stream plus a QA pass, cut by the owner.
- **Handoff.** No unilateral takeover of an in-progress stream. Stalled work is
  handed off by issue or PR comment and reassigned by the owner.

## Phase 0: Foundations (complete)

No user-visible features, so no release tag.

- Decide the top-down perspective: 2D sprites vs 3D low-angle view. Recorded in
  DESIGN.md, since it shapes every later phase. Decided 2026-12-12: 3D low-angle.
- Repo hygiene: untrack game/.vscode/ and game/game.slnx, add *.slnx to
  .gitignore, fix the README structure block (everything lives under game/),
  pin the Unity version string to the actual 6000.7.0f1.
- Create game/Assets/Scripts/ and test scaffolding (EditMode and PlayMode test
  assemblies). com.unity.test-framework is already in the manifest.
- Decide two deferred items explicitly (decided 2026-12-12): Unity YAML merge
  strategy and CI are both deferred. UnityYAMLMerge merge-driver rules go into
  .gitattributes at the first scene conflict; no Unity test CI for now,
  revisited with the Phase 4 build pipeline decision.
- Add the VERSION file starting at 0.0.0.
- Resolve existing issues: draft the #3 data-flow diagram, close or re-scope #4
  (the repo structure it describes already exists).

## Phase 1: Core gameplay prototype (complete, v0.1.0)

Goal: one graybox map where the core loop is playable end to end.

- Player top-down controller driven by the Input System actions asset
  (InputSystem_Actions.inputactions), no legacy Input.GetKey code.
- Hidden item spawn and pickup collection.
- Minimal flow: start, play, win when all items are found, lose when the timer
  runs out.
- EditMode and PlayMode tests covering pickup logic and the timer.

Target release: v0.1.0, first playable prototype.

## Phase 2: Full game loop and feel (issue #6, target v0.2.0)

Goal: a complete, replayable single-player loop with proper game state.

- **2A Game state and flow (complete, #24).** GameManager state machine with
  menu, playing, paused, win and lose states; Esc pause per DESIGN.md; clean
  restart. Owner surface: GameManager.cs, GameStateMachine.cs.
- **2B Placement and start fairness (complete, #25, #26).** Randomized item
  placement with a clear spawn zone and minimum spacing; player movement locked
  until a run starts so the menu cannot be used to pre-position. Owner surface:
  ItemPlacer.cs, PlayerController.cs.
- **2C Feedback pass (open, issue #29).** Audio cues and simple VFX for
  pickup, win and lose, hung off the existing RunController and PickupTracker
  events, plus HUD and end-screen readability polish. Owner surface: new
  feedback scripts and the HUD section of PrototypeSceneBuilder. Do not edit
  RunController or Collectible; subscribe to their events instead.
- **2D Difficulty tuning (open, issue #30).** Timer length, item visibility
  and spacing, fed by owner playtests. Owner surface: RunController and
  ItemPlacer serialized constants, plus tuning notes in DESIGN.md.

Target release: v0.2.0, complete single-player loop.

## Phase 3: Leaderboard integration (target v0.3.0)

Goal: scores submitted to and readable from the cloud leaderboard.

- **3A Contract finalization (open, issue #31).** Endpoints, auth model and
  offline behavior for the DESIGN.md payload, plus the owner-confirmed
  score-rule wording: a win submits completion time, lower is better; a loss
  submits nothing. Owner surface: DESIGN.md sections 1 and 3.
- **3B Game-side client (open, issue #32).** ILeaderboardService with a mock
  implementation for offline and dev play and an HTTP implementation behind it;
  tests against the mock. Owner surface: new Services scripts plus a single
  wiring hook in GameManager.
- **3C Dashboard (open, birch-frontend repo).** Built by the companion-repo
  agent against the finalized contract; outside this repo.

Target release: v0.3.0, live score submission working end to end.

## Phase 4: Release candidate (target v1.0.0)

Goal: a shippable Windows build, coordinated with the dashboard launch.

- **4A Build pipeline (open).** Windows build script first; GitHub Actions build
  only if the Phase 0 CI decision says yes. Owner surface: build scripts and
  CI config.
- **4B Content pass (open).** Replace graybox art with final assets; binaries go
  through LFS. Owner surface: asset folders and the scene builder's material
  references.
- **4C Performance and stability pass (open).** Target PC platform. Owner
  surface: player and camera scripts.
- **4D Launch coordination (open).** Coordinate v1.0.0 with the birch-frontend
  dashboard going live.

## Not planned at this time

Carried from DESIGN.md: local multiplayer and co-op, mobile touch controls,
and character customization are not planned at this time, but possible to
revisit later as experimental features. This project is a learning vehicle
first; AAA-scope features are explicitly not the goal.

## Idea pool

The pool lives in GitHub Issues labeled `idea`; nothing is listed here until it
is promoted. A promoted idea becomes a workstream in the next planning edit,
with its issue closed and linked back to the workstream.