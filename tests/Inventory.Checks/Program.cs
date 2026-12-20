using Wizzard.Gameplay.Inventory;

var catalog = new[]
{
    new ItemDefinition("sword", Slot.MainHand, false),
    new ItemDefinition("greatsword", Slot.MainHand, true),
    new ItemDefinition("shield", Slot.OffHand, false),
    new ItemDefinition("coat", Slot.Body, false),
};

Loadout New() => new(catalog, 2);
static Item Make(string key, int n) => new(new Guid(n, 0, 0, new byte[8]), key);
static void Expect<T>(T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
        throw new InvalidOperationException($"Expected {expected}; received {actual}.");
}

var cases = new (string Name, Action Run)[]
{
    ("pickup advances exactly once", () => {
        var loadout = New(); var item = Make("coat", 1);
        Expect(Result.Applied, loadout.PickUp(item, 0, 0));
        Expect(1L, loadout.Capture().Revision);
        Expect<Item?>(item, loadout.Capture().Bag[0]);
    }),
    ("stale UI command is rejected", () => {
        var loadout = New(); loadout.PickUp(Make("coat", 1), 0, 0);
        Expect(Result.StaleRevision, loadout.Equip(0, Slot.Body, 0));
        Expect(1L, loadout.Capture().Revision);
        Expect(0, loadout.Capture().Equipment.Length);
    }),
    ("unknown definition cannot enter state", () => {
        var loadout = New();
        Expect(Result.UnknownItem, loadout.PickUp(Make("missing", 1), 0, 0));
        Expect(0L, loadout.Capture().Revision);
    }),
    ("duplicate instance is rejected while equipped", () => {
        var loadout = New(); var item = Make("coat", 1);
        loadout.PickUp(item, 0, 0); loadout.Equip(0, Slot.Body, 1);
        Expect(Result.DuplicateItem, loadout.PickUp(item, 1, 2));
        Expect<Item?>(null, loadout.Capture().Bag[1]);
    }),
    ("equip validates destination slot", () => {
        var loadout = New(); var item = Make("coat", 1);
        loadout.PickUp(item, 0, 0);
        Expect(Result.WrongSlot, loadout.Equip(0, Slot.MainHand, 1));
        Expect<Item?>(item, loadout.Capture().Bag[0]); Expect(1L, loadout.Capture().Revision);
    }),
    ("swap works with a completely full bag", () => {
        var loadout = New(); var old = Make("sword", 1); var replacement = Make("sword", 2);
        loadout.PickUp(old, 0, 0); loadout.Equip(0, Slot.MainHand, 1);
        loadout.PickUp(replacement, 0, 2); loadout.PickUp(Make("coat", 3), 1, 3);
        Expect(Result.Applied, loadout.Equip(0, Slot.MainHand, 4));
        Expect<Item?>(old, loadout.Capture().Bag[0]);
        Expect(replacement, loadout.Capture().Equipment.Single().Item);
    }),
    ("two-handed weapon cannot evict shield", () => {
        var loadout = New();
        loadout.PickUp(Make("shield", 1), 0, 0); loadout.Equip(0, Slot.OffHand, 1);
        loadout.PickUp(Make("greatsword", 2), 0, 2);
        Expect(Result.HandsConflict, loadout.Equip(0, Slot.MainHand, 3));
        Expect(3L, loadout.Capture().Revision);
        Expect(Slot.OffHand, loadout.Capture().Equipment.Single().Slot);
    }),
    ("shield cannot enter occupied two-handed loadout", () => {
        var loadout = New(); var shield = Make("shield", 2);
        loadout.PickUp(Make("greatsword", 1), 0, 0); loadout.Equip(0, Slot.MainHand, 1);
        loadout.PickUp(shield, 0, 2);
        Expect(Result.HandsConflict, loadout.Equip(0, Slot.OffHand, 3));
        Expect<Item?>(shield, loadout.Capture().Bag[0]);
    }),
    ("unequip refuses to overwrite an occupied bag cell", () => {
        var loadout = New();
        loadout.PickUp(Make("coat", 1), 0, 0); loadout.Equip(0, Slot.Body, 1);
        loadout.PickUp(Make("shield", 2), 0, 2);
        Expect(Result.Occupied, loadout.Unequip(Slot.Body, 0, 3));
        Expect(3L, loadout.Capture().Revision);
        Expect(Result.Applied, loadout.Unequip(Slot.Body, 1, 3));
        Expect(0, loadout.Capture().Equipment.Length);
        Expect("coat", loadout.Capture().Bag[1]?.DefinitionKey);
    }),
    ("snapshots detach their arrays", () => {
        var loadout = New(); var item = Make("coat", 1);
        loadout.PickUp(item, 0, 0); loadout.Equip(0, Slot.Body, 1);
        var snapshot = loadout.Capture();
        snapshot.Bag[0] = item;
        snapshot.Equipment[0] = new Equipped(Slot.MainHand, Make("sword", 2));
        Expect<Item?>(null, loadout.Capture().Bag[0]);
        Expect(Slot.Body, loadout.Capture().Equipment.Single().Slot);
    }),
    ("invalid indices and empty cells are no-ops", () => {
        var loadout = New();
        Expect(Result.InvalidIndex, loadout.PickUp(Make("coat", 1), -1, 0));
        Expect(Result.InvalidIndex, loadout.Unequip(Slot.Body, 2, 0));
        Expect(Result.Empty, loadout.Equip(0, Slot.Body, 0));
        Expect(0L, loadout.Capture().Revision);
    }),
};

var failures = 0;
foreach (var (name, check) in cases)
{
    try { check(); Console.WriteLine($"PASS: {name}"); }
    catch (Exception ex) { failures++; Console.Error.WriteLine($"FAIL: {name}: {ex.Message}"); }
}
Console.WriteLine($"{cases.Length - failures}/{cases.Length} checks passed");
return failures == 0 ? 0 : 1;
