using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using HackerSpace.ServerManager.Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Core.Features.Query;

public record GetAllUsersQuery : IRequest<IEnumerable<UserSummary>>;

public sealed class GetAllUsersQueryHandler 
    : BaseFeature<User>, IRequestHandler<GetAllUsersQuery, IEnumerable<UserSummary>>
{
    public GetAllUsersQueryHandler(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }

    public async Task<IEnumerable<UserSummary>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await Repository.FindAsync(u => true, i => i.Wallet, f => f.Role, r => r.Statistics);
        if(!users.Any()) return Enumerable.Empty<UserSummary>();

        var userSummary = users
            .Select(u => new UserSummary(u.Id, u.GlobalName, u.GuildName, u.Role.Name, (int)u.Statistics.Level));

        return  userSummary;
    }
}
