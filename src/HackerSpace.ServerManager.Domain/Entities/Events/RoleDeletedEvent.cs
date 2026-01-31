using MediatR;

namespace HackerSpace.ServerManager.Domain.Entities.Events;

public record RoleDeletedEvent(ulong RoleId) : INotification;
