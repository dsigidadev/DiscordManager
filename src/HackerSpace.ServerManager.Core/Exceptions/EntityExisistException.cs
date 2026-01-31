namespace HackerSpace.ServerManager.Core.Exceptions;

public class EntityExisistException : Exception
{
    public EntityExisistException(string type)
        : base($"Entity \"{type}\" exisist.")
    {
    }
}