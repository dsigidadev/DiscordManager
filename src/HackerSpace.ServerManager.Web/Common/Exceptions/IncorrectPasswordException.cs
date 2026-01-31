namespace HackerSpace.ServerManager.Web.Common.Exceptions;

public class IncorrectPasswordException : Exception
{
    public IncorrectPasswordException(string? message)
        : base($"Incorrect password. {message}") { }
}
