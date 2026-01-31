using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;

namespace HackerSpace.ServerManager.Core.Features.Accounts.Command;

public record DeleteAccountCommand(ulong AccountId) : IRequest<ulong>;
public sealed class DeleteAccountCommandHandler 
    : BaseFeature<Account>,IRequestHandler<DeleteAccountCommand, ulong>
{
    public DeleteAccountCommandHandler
        (IUnitOfWork unitOfWork) : base(unitOfWork) { }

    public async Task<ulong> Handle
        (DeleteAccountCommand request, CancellationToken cancellationToken)
    {
        var account = await Repository.GetByIdAsync(request.AccountId);
        if (account is null)
            throw new NotFoundException("Account", request.AccountId);

        Repository.Delete(account);
        await UnitOfWork.SaveChangesAsync();
        return request.AccountId;
    }
}

