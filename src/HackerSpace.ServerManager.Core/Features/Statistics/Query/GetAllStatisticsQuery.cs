using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Enums;
using HackerSpace.ServerManager.Domain.Interfaces;
using HackerSpace.ServerManager.Domain.Utils;

namespace HackerSpace.ServerManager.Core.Features.Query;

public record GetAllStatisticsQuery : IRequest<IEnumerable<StatisticsSummary>>;

public class GetAllStatisticsQueryHandler
    : BaseFeature<Statistics>, IRequestHandler<GetAllStatisticsQuery, IEnumerable<StatisticsSummary>>
{
    public GetAllStatisticsQueryHandler
        (IUnitOfWork unitOfWork) : base(unitOfWork) { }

    public async Task<IEnumerable<StatisticsSummary>> Handle
        (GetAllStatisticsQuery request, CancellationToken cancellationToken)
    {
        var userRepository = UnitOfWork.GetRepository<User>();
        var usersStatistics = await userRepository.Include(s => s.Statistics, r => r.Role);

        if (usersStatistics is null)
            return Enumerable.Empty<StatisticsSummary>();

        var statisticsSummary = usersStatistics.Select(
            s => new StatisticsSummary
            {
                UserId = s.Statistics.Id,
                AnountOfXp = s.Statistics.CountOfExperience,
                Level = s.Statistics.Level,
                MaxLimit = LevelUtils.GetMaxExperienceForLevel(s.Statistics.Level),
                MinLimit = LevelUtils.GetMinExperienceFromLevel((int)s.Statistics.Level),
                RecentExperience = s.Statistics.LastUpdated,
                Username = s.GuildName,
                RoleIconUrl = s.Role.IconUrl,
                UserRole = s.Role.Name
            });

        return statisticsSummary;
    }
}
