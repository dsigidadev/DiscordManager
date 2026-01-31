namespace HackerSpace.ServerManager.Web.Common.Exceptions;

public class RegistrationException : Exception
{
    public ulong Id { get; set; }
    public RegistrationException(string type, ulong id)
        : base($"Failed to register {id} in the {type} sysytem") { Id = id; }
}
