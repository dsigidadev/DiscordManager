namespace HackerSpace.ServerManager.Core.Common;

public interface IPasswordHasher
{
    public string Hash(string password);
    public bool Verify(string passwordHash, string passwordInput);
}
