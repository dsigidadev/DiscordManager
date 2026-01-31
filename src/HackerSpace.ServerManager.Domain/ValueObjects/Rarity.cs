using CSharpFunctionalExtensions;

namespace HackerSpace.ServerManager.Domain.ValueObjects;

public class Rarity : ValueObject
{
    public static readonly Rarity Common = new(nameof(Common));
    public static readonly Rarity Uncommon = new(nameof(Uncommon));
    public static readonly Rarity Rare = new(nameof(Rare));
    public static readonly Rarity Epic = new(nameof(Epic));

    private static readonly Rarity[] _all = new[] { Common, Uncommon, Rare, Epic };

    public string Value { get; }

    private Rarity(string value)
    {
        Value = value;
    }

    public static Result<Rarity> Create(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return Result.Failure<Rarity>("Value is requiered");

        var status = input.Trim().ToLower();

        if (_all.Any(a => a.Value.ToLower() == status) == false)
            return Result.Failure<Rarity>("Value is invalid");

        return new Rarity(status);
    }

    protected override IEnumerable<IComparable> GetEqualityComponents()
    {
        yield return Common;
        yield return Uncommon;
        yield return Rare;
        yield return Epic;
    }
}