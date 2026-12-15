# Roadmap

The plan of record for the PickUp (Project Birch) game app. Numbered phases with
deliverables and target releases, ordered by dependencies. This is a plan, not a
promise: reorders need owner approval.

Scope note: this roadmap covers the game app in this repo only. The web dashboard
lives in the separate birch-frontend repo (owner: tonyjly). The only surface shared
between the two is the leaderboard API contract, handled in Phase 3. A backend repo
for leaderboard endpoints may be created later; until then the contract is defined
in DESIGN.md.

Versioning: semantic versioning (MAJOR.MINOR.PATCH). The version lives in the
VERSION file at the repo root as the single source of truth (Unity adaptation of
the cross-repo Directory.Build.props policy). Each release tag gets a git tag, a
CHANGELOG entry, and a GitHub Release once the first tag lands.

## Phase 0: Foundations (setup)

No user-visible features, so no release tag.

- Decide the top-down perspective: 2D sprites vs 3D low-angle view. Record the
  choice in DESIGN.md, since it shapes every later phase.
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

## Phase 1: Core gameplay prototype (issue #5)

Goal: one graybox map where the core loop is playable end to end.

- Player top-down controller driven by the Input System actions asset
  (InputSystem_Actions.inputactions), no legacy Input.GetKey code.
- Hidden item spawn and pickup collection.
- Minimal flow: start, play, win when all items are found, lose when the timer
  runs out.
- EditMode and PlayMode tests covering pickup logic and the timer.

Target release: v0.1.0, first playable prototype.

## Phase 2: Full game loop and feel (issue #6)

Goal: a complete, replayable single-player loop with proper game state.

- GameManager state machine: menu, playing, paused, win, lose. Pause menu on Esc
  per DESIGN.md.
- Randomized item placement per run and a clean restart flow.
- Feedback pass: audio cues, simple VFX, and in-game UI (timer, collected count).
- Difficulty tuning through playtests (timer length, item visibility).
- Update DESIGN.md in the same PR as any gameplay rule change.

Target release: v0.2.0, complete single-player loop.

## Phase 3: Leaderboard integration

Goal: scores submitted to and readable from the cloud leaderboard.

- API contract with birch-frontend: POST the score payload defined in DESIGN.md,
  GET top scores. Document endpoints, auth model, and offline behavior in
  DESIGN.md so tonyjly can build the dashboard against it.
- Adapter layer in the game: an ILeaderboardService interface with a mock
  implementation for offline and dev play, and an HTTP implementation behind it.
- Key handling: leaderboard and API keys via environment variables, never in the
  repo (per repo rules).
- Tests against the mocked service.

Target release: v0.3.0, live score submission working end to end.

## Phase 4: Release candidate

Goal: a shippable Windows build, coordinated with the dashboard launch.

- Windows build pipeline: manual build script first, GitHub Actions build only if
  the Phase 0 CI decision says yes.
- Content pass: replace graybox art with final assets (binaries go through LFS).
- Performance and stability pass on the target PC platform.
- Coordinate v1.0.0 with the birch-frontend dashboard going live.

Target release: v1.0.0, first public release.

## Not planned at this time

Carried from DESIGN.md: local multiplayer and co-op, mobile touch controls,
and character customization are not planned at this time, but possible to
revisit later as experimental features. This project is a learning vehicle
first; AAA-scope features are explicitly not the goal.