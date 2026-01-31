using System.ComponentModel.DataAnnotations;

namespace HackerSpace.ServerManager.Domain.Entities;

public abstract class Identity
{
    [Key]
    public ulong Id { get; set; }
}
