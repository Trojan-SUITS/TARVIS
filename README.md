# TARVIS

USC Trojan SUITS project for NASA SUITS 2026–27.

## Repository structure

- `TARVIS/` contains the Unity application. Open this folder in Unity Hub using Unity 2022.3.62f1.
  - `Assets/Scripts/` contains application code organized by module (MissionState, Procedures, Navigation, Warnings, Voice, and Presentation).
  - `Assets/Tests/EditMode/` contains tests that run in the Unity editor without entering Play Mode.
  - `Assets/Tests/PlayMode/` contains tests that exercise runtime and scene behavior.
  - `Assets/Scenes/`, `Assets/Prefabs/`, and `Assets/Materials/` contain their respective Unity assets.
  - `Packages/` and `ProjectSettings/` contain package dependencies and shared Unity project settings.
- `documentation/` contains project documentation.
  - [developer/](documentation/developer/) — Development environment setup, repository navigation, and contribution guides.
  - [user_manual/](documentation/user_manual/) — Instructions for using TARVIS.
  - [architecture/](documentation/architecture/) — High-level technical design, module responsibilities, diagrams, and data flows.
  - [examples/](documentation/examples/) — Worked examples, sample data, and feature-specific illustrations. Organize additional examples into subfolders as needed.
- `.github/workflows/` contains GitHub Actions workflow definitions.

The local NASA TSS simulator is containerized under `services/tss/`. See the [Docker development guide](documentation/developer/docker.md) for setup and testing. AI model training and conversion code can live under `ai/`, with any tests for standalone components kept alongside their source.

## Development

See the [branching strategy](documentation/developer/branching-strategy.md) and [repository ignore rules](documentation/developer/gitignore.md) before contributing.

Add Unity tests using the Unity Test Framework and commit their assembly definitions and associated asset metadata when creating them.
