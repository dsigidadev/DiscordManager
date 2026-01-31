using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Entities.Events;
using HackerSpace.ServerManager.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Core.Features.Commands;

public record DeleteRoleCommand(ulong RoleId) : IRequest<ulong>;

public sealed class DeleteRoleCommandHandler 
    : BaseFeature<ServerRole>, IRequestHandler<DeleteRoleCommand, ulong>
{
    private readonly IPublisher _publisher;

    public DeleteRoleCommandHandler(IUnitOfWork unitOfWork, IPublisher publisher)
        : base(unitOfWork) => (_publisher) = (publisher);

    public async Task<ulong> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var role = (await Repository.GetByIdAsync(request.RoleId))
            ?? throw new NotFoundException("Role", request.RoleId);
       
        Repository.Delete(role);
        await UnitOfWork.SaveChangesAsync();

        await _publisher.Publish(new RoleDeletedEvent(role.Id));
        return role.Id;
    }
}
