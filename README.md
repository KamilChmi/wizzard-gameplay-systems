# WIZZARD Gameplay Systems

[![CI status](https://github.com/KamilChmi/wizzard-gameplay-systems/actions/workflows/validate.yml/badge.svg?branch=main)](https://github.com/KamilChmi/wizzard-gameplay-systems/actions/workflows/validate.yml) · [WIZZARD Interactive](https://github.com/KamilChmi)

An equip command either updates the complete loadout or leaves the inventory unchanged. I use this standalone C# sample to show how separating item rules from scenes and input makes inventory behavior testable without an engine.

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

The console harness prints each result and exits nonzero on any failure. For gameplay and project context, see my [FORSAKEN case study and evidence](https://github.com/KamilChmi/KamilChmi/blob/main/projects/forsaken/README.md).

## Verification

The [verified workflow run](https://github.com/KamilChmi/wizzard-gameplay-systems/actions/runs/50603648526) passed locked restore, a release build with warnings treated as errors, and **11/11 checks on each of Ubuntu and Windows**. The suite tests loadout rules directly. Godot and FORSAKEN's runtime are outside its scope. The [tested source snapshot](https://github.com/KamilChmi/wizzard-gameplay-systems/tree/6941a057fe46d1a8462c569788f3ca3f86f6efa9) remains available separately from documentation changes.

### Join the conversation

Discuss gameplay, inventory and equipment systems and follow my project updates in the [official WIZZARD Interactive Discord](https://discord.gg/K6xVHGqWfK).
