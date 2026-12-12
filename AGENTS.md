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