# WIZZARD Gameplay Systems

I built this small C# loadout demonstration to make a common RPG interaction precise: equipping an item should either complete as one state change or leave the inventory exactly as it was. I keep the state model separate from scenes and input so the rules are testable without running an engine.

- [Loadout core](src/Inventory/Loadout.cs): unique item identity, bag-to-equipment transfers and swaps, mutually exclusive hand rules, and revision-checked commands.
- [Automated checks](tests/Inventory.Checks/Program.cs): rejected commands, full-bag swaps, hand conflict in both directions and detached snapshots.
- [Architecture and Godot integration boundary](docs/architecture.md) · [Provenance](PROVENANCE.md).

## Reproduce

Install the .NET 8 SDK. The demo has no external package dependencies.

```sh
dotnet restore tests/Inventory.Checks/Inventory.Checks.csproj --locked-mode
dotnet build tests/Inventory.Checks/Inventory.Checks.csproj -c Release --no-restore -warnaserror
dotnet run --project tests/Inventory.Checks/Inventory.Checks.csproj -c Release --no-build --no-restore
```

The console harness prints each result and exits nonzero on any failure. The [CI definition](.github/workflows/validate.yml) runs the same commands on Linux and Windows. This is a standalone .NET example, not FORSAKEN source or a running Godot scene. For project context see my [FORSAKEN case study and evidence](https://github.com/KamilChmi/KamilChmi/blob/main/projects/forsaken/README.md).
