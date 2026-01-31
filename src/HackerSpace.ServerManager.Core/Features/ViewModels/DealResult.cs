namespace HackerSpace.ServerManager.Core.Features.ViewModels;

public record DealResult
{
    private DealResult(bool status, string message, DealParameters parameters)
    {
        Status = status;
        Message = message;
        Parameters = parameters;
        Created = DateTimeOffset.UtcNow;
    }

    public bool Status { get; init; }
    public string Message { get; init; }
    public DealParameters Parameters { get; init; }
    public DateTimeOffset Created { get; init; }

    public static DealResult Success(string message, DealParameters parameters)
        => new(true, message, parameters);

    public static DealResult Fail(string message, DealParameters parameters)
        => new(false, message, parameters);

    public static implicit operator Func<object>(DealResult v)
    {
        throw new NotImplementedException();
    }
}

