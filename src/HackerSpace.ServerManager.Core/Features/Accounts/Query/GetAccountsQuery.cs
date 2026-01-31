using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;

namespace HackerSpace.ServerManager.Core.Features.Accounts.Query;

public record GetAccountsQuery : IRequest<IEnumerable<AccountInformation>>;

public sealed class GetAccountsQueryHandler
    : BaseFeature<Account>, IRequestHandler<GetAccountsQuery, IEnumerable<AccountInformation>>
{
    public GetAccountsQueryHandler
        (IUnitOfWork unitOfWork) : base(unitOfWork) { }

    public async Task<IEnumerable<AccountInformation>> Handle
        (GetAccountsQuery request, CancellationToken cancellationToken)
    {
        var accounts = await Repository.GetAllAsync();
        if (accounts is null)
            return Enumerable.Empty<AccountInformation>();

        var accountInformation = accounts.Select(a =>
            new AccountInformation()
            {
                Id = a.Id,
                Name = a.Name,
                Role = a.Roles.ToString()
            });
        return accountInformation;
    }
}
