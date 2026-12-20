# Inventory boundaries

- **Catalog:** I identify item types with case-sensitive definition keys. An item instance has a separate GUID. The same instance cannot exist in the bag and equipment at once.
- **State:** The bag has fixed cells. Equipped items have one entry per slot. The core is the only mutable owner; a captured state has detached arrays of immutable records.
- **Commands:** The caller supplies the revision it last rendered. The loadout validates revision, inputs and slot invariants before changing state. A successful command advances the revision once. A swap returns the old item to the incoming item's bag cell, even when no empty cells are available.
- **Equipment rules:** A two-handed main-hand item and an off-hand item cannot coexist. The model rejects the operation instead of automatically evicting an item.
- **Godot boundary:** A Godot .NET adapter could create a single loadout, submit commands on the gameplay thread and refresh a Control tree from snapshots. When a command returns `StaleRevision`, the adapter should refresh and ask for a new player action, not silently replay a drag against changed cells. This adapter is not implemented or tested here.

I did not add persistence, item stacking, drag-and-drop UI, threading, server authority, or inventory replication. A revision check helps stale UI commands; it is not a synchronization primitive.
