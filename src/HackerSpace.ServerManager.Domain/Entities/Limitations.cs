namespace HackerSpace.ServerManager.Domain.Entities;

public class Limitations : Identity
{
    public string Description { get; set; }
    public int Level { get; set; } = 0;
    public ServerRole? Role { get; set; }
    public ulong? ServerRoleId { get; set; }

}