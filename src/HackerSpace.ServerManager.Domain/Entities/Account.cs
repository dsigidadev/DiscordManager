using HackerSpace.ServerManager.Domain.Enums;

namespace HackerSpace.ServerManager.Domain.Entities;

public class Account : Identity
{
    public string Name { get; set; }
    public Roles Roles { get; set; }
    public string Password { get; set; }
}
