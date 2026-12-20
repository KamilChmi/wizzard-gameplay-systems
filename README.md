# WIZZARD Gameplay Systems

[![CI status](https://github.com/KamilChmi/wizzard-gameplay-systems/actions/workflows/validate.yml/badge.svg?branch=main)](https://github.com/KamilChmi/wizzard-gameplay-systems/actions/workflows/validate.yml) · [WIZZARD Interactive](https://github.com/KamilChmi)

I built this small C# loadout demonstration to make a common RPG interaction precise: equipping an item should either complete as one state change or leave the inventory exactly as it was. I keep the state model separate from scenes and input so the rules are testable without running an engine.

- [Loadout core](src/Inventory/Loadout.cs): unique item identity, bag-to-equipment transfers and swaps, mutually exclusive hand rules, and revision-checked commands.
- [Automated checks](tests/Inventory.Checks/Program.cs): rejected commands, full-bag swaps, hand conflict in both directions and detached snapshots.
- [Architecture and Godot integration boundary](docs/architecture.md) · [Provenance](PROVENANCE.md).

[View the inventory architecture diagram](assets/engineering-preview.svg).

## Quick start

Install the .NET 8 SDK. The demo has no external package dependencies.

```sh
git clone https://github.com/KamilChmi/wizzard-gameplay-systems.git
cd wizzard-gameplay-systems
```

Then run from the repository root:

```sh
dotnet restore tests/Inventory.Checks/Inventory.Checks.csproj --locked-mode
dotnet build tests/Inventory.Checks/Inventory.Checks.csproj -c Release --no-restore -warnaserror
dotnet run --project tests/Inventory.Checks/Inventory.Checks.csproj -c Release --no-build --no-restore
```

The console harness prints each result and exits nonzero on any failure. This is a standalone .NET example, not FORSAKEN source or a running Godot scene. For project context see my [FORSAKEN case study and evidence](https://github.com/KamilChmi/KamilChmi/blob/main/projects/forsaken/README.md).

## Verification

The [verified workflow run](https://github.com/KamilChmi/wizzard-gameplay-systems/actions/runs/50603648526) passed locked restore, a release build with warnings treated as errors, and **11/11 checks on each of Ubuntu and Windows**. It exercised the standalone loadout logic, not the Godot editor or game runtime. The [tested source snapshot](https://github.com/KamilChmi/wizzard-gameplay-systems/tree/6941a057fe46d1a8462c569788f3ca3f86f6efa9) remains available separately from documentation changes.
