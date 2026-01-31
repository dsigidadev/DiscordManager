using CSharpFunctionalExtensions;

namespace HackerSpace.ServerManager.Domain.ValueObjects;

public class Period : ValueObject
{
    private Period(DateTime start, DateTime end)
    {
        Start = start;
        End = end;
    }

    public DateTime Start { get; }
    public DateTime End { get; }

    public static Result<Period> Create(DateTime start, DateTime end)
    {
        var time = new Period(start, end);
        return Result.Success<Period>(time);
    }

    protected override IEnumerable<IComparable> GetEqualityComponents()
    {
        yield return Start;
        yield return End;
    }
}