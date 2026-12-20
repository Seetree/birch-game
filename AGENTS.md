# AGENTS.md

Guidance for humans and agents working in this repo.

## What this is

PickUp (Project Birch) is a Unity PC game: a top-down item-collect run against a
timer, with scores submitted to a cloud leaderboard. The companion web dashboard
lives in a separate repo, birch-frontend. This repo is the game app only.

## Layout

- The Unity project lives in `game/`. Open that folder in the Unity Editor, not
  the repo root.
- Gameplay code goes in `game/Assets/Scripts/`.
- `DESIGN.md` is the design spec: gameplay rules and the leaderboard API payload.
  Update it in the same pull request as any gameplay rule change.
- `ROADMAP.md` is the plan of record.

## Unity rules

- Never commit `Library/`, `Temp/`, `obj/`, `Logs/`, `Build/`, or
  `UserSettings/`. They are gitignored; keep them that way.
- Every `.meta` file is committed together with the asset or script it belongs
  to. Never move or rename an asset without its `.meta`.
- Use the Input System actions asset
  (`game/Assets/InputSystem_Actions.inputactions`). Do not add new
  `Input.GetKey` code.
- Ask the maintainer before adding a Unity package or third-party dependency.
- Run EditMode and PlayMode tests before opening a pull request.

## Secrets

- Leaderboard and API keys belong in environment variables or
  `game/UserSettings/`, never in the repo.

## Contributing

- Branch off `main` with a `feat/`, `fix/`, `chore/`, or `docs/` prefix and a
  kebab-case name.
- Conventional commits: `type(scope): imperative subject` under 72 characters,
  with a short why-paragraph body.
- Open a pull request into `main`; the maintainer merges. Label each PR with one
  type (bug, enhancement, documentation) and one area (gameplay, unity, docs).
- `notes/` holds personal working notes and is gitignored. Never commit it.

## Parallel work

- Phases are release milestones; the work inside a phase runs as parallel
  workstreams listed in ROADMAP.md, each with an owner surface. Take a
  workstream that does not overlap an open one.
- Keep pull request file sets disjoint. Scene changes go through
  PrototypeSceneBuilder only; the stream that changes the builder commits the
  rebuilt scene.
- Stacked pull requests are allowed; the maintainer orders the merges.
- Major new scope goes to the idea pool: open a GitHub Issue labeled `idea`.
  Never propose roadmap scope via pull request or direct ROADMAP edit. The
  maintainer triages and promotes.
- In-scope additions may ship without prior approval when they touch no other
  workstream's files and change no documented rule, including hooks and
  abstract seams. Anything release-visible or cross-cutting goes to the idea
  pool. New Unity packages still need maintainer ask.
- Work follows dependencies, not phase boundaries. A stream starts when its
  contract or seam dependency has merged, even while an earlier phase still has
  open streams. Release tags stay phase-gated: the maintainer cuts the version
  after the phase's last stream merges and a QA pass runs.
- Never take over an in-progress stream. Ownership transfers only by explicit
  handoff: the current agent posts status on the stream's issue or PR and the
  maintainer reassigns. When idle, take QA passes, new test coverage for merged
  work, or idea-pool issues instead.
- Every merged pull request must leave main shippable: no half-wired features,
  no dead code behind unused flags.
- Prefer event-subscriber components over edits to hub scripts such as
  GameManager or RunController; hub edits stay additive. Scene commits
  serialize by merge order; whoever merges second rebases.
- Claim your stream: one active branch per stream, check remote branches before
  starting, and update the stream's status line in ROADMAP in the pull request
  that completes it.
- Docs edits stay inside the section the workstream owns.
- When running Unity in parallel on one machine, give each stream its own git
  worktree: a separate checkout folder with its own branch, Unity Library
  cache, and Temp lock, so editors and test runs never collide.
- Each workstream has a linked GitHub Issue as its working thread: acceptance
  criteria, dependencies, and the decision log. ROADMAP.md stays the board;
  status flips only in the pull request that completes the stream, and the
  issue closes on merge.