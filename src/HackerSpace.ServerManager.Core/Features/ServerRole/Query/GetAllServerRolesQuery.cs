using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Core.Features.Query;

public record GetAllServerRolesQuery(bool FromCache = true) : IRequest<IEnumerable<ServerRoleInfo>>;

public sealed class GetAllServerRolesQueryHandler
    : BaseFeature<ServerRole>, IRequestHandler<GetAllServerRolesQuery, IEnumerable<ServerRoleInfo>>
{    
    private readonly IMemoryCache _memoryCache;

    public GetAllServerRolesQueryHandler
        (IUnitOfWork unitOfWork, IMemoryCache cache) : base(unitOfWork)
        => _memoryCache = cache;

    public async Task<IEnumerable<ServerRoleInfo>> Handle(GetAllServerRolesQuery request, CancellationToken cancellationToken)
    {
        if(request.FromCache)
        {
            var rolesFromCache = await GetRolesFromCacheAsync();
            if (rolesFromCache is not null) return rolesFromCache.Select(r => new ServerRoleInfo(r.Id, r.Name, r.Level));
        }

        var rolesFromDb = await Repository.GetAllAsync();
        if (!rolesFromDb.Any()) return Enumerable.Empty<ServerRoleInfo>();
        _memoryCache.Set(ServerRoleConstants.RolesKey, rolesFromDb);

        return rolesFromDb.Select(r => new ServerRoleInfo(r.Id, r.Name, r.Level));
    }

    private async Task<IEnumerable<ServerRole>> GetRolesFromCacheAsync()
    {
        var inTheCache = _memoryCache.TryGetValue(ServerRoleConstants.RolesKey, out IEnumerable<ServerRole> roles);
        if (!inTheCache)
            return null;
        return roles;
    }
}

