using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using HackerSpace.ServerManager.Domain.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace HackerSpace.ServerManager.Core.Features.Query;

public record GetStatisticsByIdQuery(ulong Id) : IRequest<StatisticsSummary>;

public sealed class GetStatisticsByIdQueryHandler
    : BaseFeature<Statistics>, IRequestHandler<GetStatisticsByIdQuery, StatisticsSummary>
{
    private readonly IMemoryCache _memoryCache;

    public GetStatisticsByIdQueryHandler
        (IUnitOfWork unitOfWork, IMemoryCache memoryCache) : base(unitOfWork) 
    { 
        _memoryCache = memoryCache;
    }

    public async Task<StatisticsSummary> Handle
        (GetStatisticsByIdQuery request, CancellationToken cancellationToken)
    {
        var statistics = await Repository.GetByIdAsync(request.Id);
        if (statistics is null)
            throw new NotFoundException("Statistics", request.Id);

        var userRepository = UnitOfWork.GetRepository<User>();
        var user = await userRepository.GetFirstOrDefaultAsync(u => u.Id == request.Id, include: u => u.Include(r => r.Role));
        if(user is null) throw new NotFoundException("User", request.Id);

        var response = new StatisticsSummary
        {
            UserId = statistics.Id,
            AnountOfXp = statistics.CountOfExperience,
            Level = statistics.Level,
            MaxLimit = LevelUtils.GetMaxExperienceForLevel(statistics.Level),
            MinLimit = LevelUtils.GetMinExperienceFromLevel((int)statistics.Level),
            RecentExperience = statistics.LastUpdated,
            UserRole = user.Role.Name,
            RoleIconUrl = user.Role.IconUrl
        };
        return response;
    }
}
