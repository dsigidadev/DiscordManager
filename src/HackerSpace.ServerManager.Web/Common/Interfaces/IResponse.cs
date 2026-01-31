namespace HackerSpace.ServerManager.Web;

public interface IResponse<T>
{
    bool IsSuccess { get; }
    T? Value { get; }
    string? Error { get; }
}