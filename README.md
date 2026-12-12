# PickUp (Project Birch)

A PC game built with Unity, featuring a cloud-connected leaderboard and a companion React web dashboard.

## Project Overview
* **Engine:** ![Unity Editor Version](https://img.shields.io/badge/dynamic/regex?url=https%3A%2F%2Fraw.githubusercontent.com%2FSeetree%2Fbirch-game%2Fmain%2Fgame%2FProjectSettings%2FProjectVersion.txt&search=m_EditorVersion%3A%20%28.%2A%29&replace=%241&label=Unity&color=blue)
* **Language:** C#
* **Platform:** PC (Windows)
* **Frontend Dashboard:** React + Vite
* **Design Spec:** See [DESIGN.md](./DESIGN.md) for gameplay rules and leaderboard specs.

## Core Gameplay
Players spawn into custom map layouts, navigate environments, and collect randomly generated hidden items before the timer runs out. High scores and completion times are automatically synced to the global leaderboard.

## Repository Structure
```text
├── game/                # Unity project (open this folder in the Editor)
│   ├── Assets/          # Scenes, settings, input actions, scripts
│   ├── Packages/        # Unity package dependencies
│   └── ProjectSettings/ # Engine configuration
├── AGENTS.md            # Working rules for humans and agents
├── DESIGN.md            # Game Design Document (GDD) & API specs
├── LICENSE
├── README.md            # Project landing page
└── ROADMAP.md           # Plan of record
```