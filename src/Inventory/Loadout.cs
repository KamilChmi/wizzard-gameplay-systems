namespace Wizzard.Gameplay.Inventory;

public enum Slot { MainHand, OffHand, Body }
public enum Result { Applied, StaleRevision, InvalidIndex, UnknownItem, DuplicateItem, Occupied, Empty, WrongSlot, HandsConflict }

public sealed record ItemDefinition(string Key, Slot Slot, bool TwoHanded);
public sealed record Item(Guid Id, string DefinitionKey);
public sealed record Equipped(Slot Slot, Item Item);
public sealed record Snapshot(long Revision, Item?[] Bag, Equipped[] Equipment);

/// <summary>Single-writer gameplay state. Each accepted command commits once; denied commands are no-ops.</summary>
public sealed class Loadout
{
    private readonly Dictionary<string, ItemDefinition> definitions;
    private readonly Item?[] bag;
    private readonly Dictionary<Slot, Item> equipped;
    private long revision;

    public Loadout(IEnumerable<ItemDefinition> catalog, int capacity)
    {
        if (capacity is < 1 or > 128)
            throw new ArgumentOutOfRangeException(nameof(capacity));
        definitions = catalog.ToDictionary(d => d.Key, StringComparer.Ordinal);
        if (definitions.Count == 0 || definitions.Values.Any(d =>
            string.IsNullOrWhiteSpace(d.Key) || !Enum.IsDefined(d.Slot) ||
            (d.TwoHanded && d.Slot != Slot.MainHand)))
            throw new ArgumentException("Invalid item catalog.", nameof(catalog));
        bag = new Item?[capacity];
        equipped = new();
    }

    public Snapshot Capture() => new(revision, (Item?[])bag.Clone(),
        equipped.OrderBy(p => p.Key).Select(p => new Equipped(p.Key, p.Value)).ToArray());

    public Result PickUp(Item item, int index, long expectedRevision)
    {
        if (expectedRevision != revision) return Result.StaleRevision;
        if (!ValidIndex(index)) return Result.InvalidIndex;
        if (item.Id == Guid.Empty || item.DefinitionKey is null ||
            !definitions.ContainsKey(item.DefinitionKey)) return Result.UnknownItem;
        if (bag.Any(v => v?.Id == item.Id) || equipped.Values.Any(v => v.Id == item.Id))
            return Result.DuplicateItem;
        if (bag[index] is not null) return Result.Occupied;

        var next = checked(revision + 1);
        bag[index] = item;
        revision = next;
        return Result.Applied;
    }

    public Result Equip(int index, Slot slot, long expectedRevision)
    {
        if (expectedRevision != revision) return Result.StaleRevision;
        if (!ValidIndex(index)) return Result.InvalidIndex;
        if (bag[index] is not Item item) return Result.Empty;

        var definition = definitions[item.DefinitionKey];
        if (definition.Slot != slot) return Result.WrongSlot;
        if ((definition.TwoHanded && equipped.ContainsKey(Slot.OffHand)) ||
            (slot == Slot.OffHand && equipped.TryGetValue(Slot.MainHand, out var mainHand)
                                  && definitions[mainHand.DefinitionKey].TwoHanded))
            return Result.HandsConflict;

        var next = checked(revision + 1);
        equipped.TryGetValue(slot, out var previous);
        equipped[slot] = item;
        bag[index] = previous;
        revision = next;
        return Result.Applied;
    }

    public Result Unequip(Slot slot, int index, long expectedRevision)
    {
        if (expectedRevision != revision) return Result.StaleRevision;
        if (!ValidIndex(index)) return Result.InvalidIndex;
        if (!equipped.TryGetValue(slot, out var item)) return Result.Empty;
        if (bag[index] is not null) return Result.Occupied;

        var next = checked(revision + 1);
        equipped.Remove(slot);
        bag[index] = item;
        revision = next;
        return Result.Applied;
    }

    private bool ValidIndex(int index) => (uint)index < (uint)bag.Length;
}
