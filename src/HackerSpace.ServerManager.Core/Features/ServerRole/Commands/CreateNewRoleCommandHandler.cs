using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Entities.Events;
using HackerSpace.ServerManager.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Core.Features.Commands;

public sealed class CreateNewRoleCommandHandler 
    : BaseFeature<ServerRole>, IRequestHandler<CreateNewRoleCommand, ulong>
{
    private readonly IPublisher _publisher;

    public CreateNewRoleCommandHandler
        (IUnitOfWork unitOfWork, IPublisher publisher) : base(unitOfWork) 
        => _publisher = publisher;

    public async Task<ulong> Handle(CreateNewRoleCommand request, CancellationToken cancellationToken)
    {
        var newRole = new ServerRole(request.RoleId, request.RoleName, request.Level, request.IconUrl);

        await Repository.InsertAsync(newRole);
        await UnitOfWork.SaveChangesAsync();

        await _publisher.Publish(new RoleAddedEvent(newRole.Id, newRole.Name, request.Level));

        return newRole.Id;
    }
}
