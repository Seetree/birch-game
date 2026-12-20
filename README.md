# PickUp (Project Birch)

![Unity](https://img.shields.io/badge/dynamic/regex?url=https%3A%2F%2Fraw.githubusercontent.com%2FSeetree%2Fbirch-game%2Fmain%2Fgame%2FProjectSettings%2FProjectVersion.txt&search=m_EditorVersion%3A%20%28.%2A%29&replace=%241&label=Unity&color=blue)
![Release](https://img.shields.io/badge/dynamic/regex?url=https%3A%2F%2Fraw.githubusercontent.com%2FSeetree%2Fbirch-game%2Fmain%2FVERSION&search=%28.%2B%29&replace=v%241&label=release&color=green)

A top-down item-collect run against the clock, built in Unity for PC. Completion
times post to a cloud leaderboard with a companion React dashboard in the
separate `birch-frontend` repo.

**Status:** v0.1.0, playable graybox prototype. Phases live in [ROADMAP.md](./ROADMAP.md).

## System requirements

Windows 11 64-bit, a quad-core class CPU, a DirectX 11 GPU with 2 GB VRAM or
more (GTX 1050 Ti / RX 560 class or newer), 8 GB RAM, and about 2 GB free
disk. Target is 1080p at 60 fps. Full spec in [DESIGN.md](./DESIGN.md),
section 2.

## Running the prototype

Prerequisites: [Unity Hub](https://unity.com/download) with editor 6000.7.0f1
(the exact version is pinned in `game/ProjectSettings/ProjectVersion.txt`).

1. Open the `game/` folder in Unity Hub. It is the Unity project root.
2. In the Editor, open the Project window and double-click
   `Assets/Scenes/PrototypeScene.unity`.
3. Press Play, then press Enter at the menu to start the run: collect every
   cube before the countdown reaches zero.

### Controls

| Input | Action |
| --- | --- |
| WASD or arrow keys | Move |
| Mouse wheel | Zoom the camera |
| Esc | Pause or resume the run |
| Enter | Start a run, or restart after an ending |

## Running the tests

- In the Editor: Window > General > Test Runner, then run EditMode and PlayMode.
- Headless with the Unity CLI on PATH: `unity test game --mode EditMode
  --editor-version 6000.7.0f1` (swap the mode for PlayMode). The per-iteration
  QA tasks are in [QA.md](./QA.md).

## Repository structure

```text
├── game/                  # Unity project (open this folder in the Editor)
│   ├── Assets/
│   │   ├── Scenes/        # PrototypeScene.unity
│   │   ├── Scripts/       # Gameplay code
│   │   └── Tests/         # EditMode and PlayMode test suites
│   ├── Packages/          # Unity package dependencies
│   └── ProjectSettings/   # Engine configuration
├── CHANGELOG.md           # Release notes
├── DESIGN.md              # Gameplay rules and leaderboard spec
├── QA.md                  # Per-iteration QA checklist
├── ROADMAP.md             # Plan of record
├── VERSION                # Version, single source of truth
├── AGENTS.md              # Working rules for humans and agents
└── README.md              # This file
```