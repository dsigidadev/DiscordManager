using MediatR;

namespace HackerSpace.ServerManager.Domain.Entities.Events;

public record RoleAddedEvent(ulong RoleId, string RoleName, int Level, string IconUrl = null) : INotification;