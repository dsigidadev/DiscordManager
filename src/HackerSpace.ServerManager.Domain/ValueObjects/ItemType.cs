using CSharpFunctionalExtensions;

namespace HackerSpace.ServerManager.Domain.ValueObjects;

public class ItemType : ValueObject
{
    public static readonly ItemType Consumable = new(nameof(Consumable));
    public static readonly ItemType Activatable = new(nameof(Activatable));

    private static readonly ItemType[] _all = new[] { Consumable, Activatable };

    public string Value { get; }

    private ItemType(string value)
    {
        Value = value;
    }

    public static Result<ItemType> Create(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return Result.Failure<ItemType>("Value is requiered");

        var status = input.Trim().ToLower();

        if (_all.Any(a => a.Value.ToLower() == status) == false)
            return Result.Failure<ItemType>("Value is invalid");

        return new ItemType(status);
    }

    protected override IEnumerable<IComparable> GetEqualityComponents()
    {
        yield return Consumable;
        yield return Activatable;
    }
}