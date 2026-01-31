using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;

namespace HackerSpace.ServerManager.Core.Features.Accounts.Command.UpdateRole;

public sealed class UpdateAccountRoleCommandHandler
    : BaseFeature<Account>, IRequestHandler<UpdateAccountRoleCommand, ulong>
{
    public UpdateAccountRoleCommandHandler
        (IUnitOfWork unitOfWork) : base(unitOfWork) { }

    public async Task<ulong> Handle
        (UpdateAccountRoleCommand request, CancellationToken cancellationToken)
    {
        var account = await Repository.GetByIdAsync(request.AccountId);
        if (account is null)
            throw new NotFoundException("Account", request.AccountId);

        account.Roles = request.Role;
        Repository.Update(account);
        await UnitOfWork.SaveChangesAsync();
        return request.AccountId;
    }
}
