using ErrorOr;
using HackerSpace.ServerManager.Core.Common.Interfaces;

namespace HackerSpace.ServerManager.Web;

public class Response<T> : IResponse<T>
{
    private string Code { get; }
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }

    private Response(string code, bool isSuccess, T? value, string? error)
    {
        Code = code;
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    public static Response<T> Success(T value) => new Response<T>("Success", true, value, null);
    public static Response<T> Failure(string error) => new Response<T>("Failure",false, default, error);

    public static Response<T> NotFound(T value) => new Response<T>("NotFound", false, value, $"Value {value} not found");
}