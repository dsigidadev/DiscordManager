namespace HackerSpace.ServerManager.Domain.Interfaces;

public interface IHasDomainEvent
{
    List<DomainEvent> DomainEvents { get; set; }
}