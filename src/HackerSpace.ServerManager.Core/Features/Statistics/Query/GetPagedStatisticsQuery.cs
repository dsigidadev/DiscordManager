using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using HackerSpace.ServerManager.Domain.Utils;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Core.Features;

public record GetPagedStatisticsQuery(PaginationParameters Parameters) : IRequest<IEnumerable<StatisticsSummary>>;

public class GetPagedStatisticsQueryHandler 
    : BaseFeature<Statistics> ,IRequestHandler<GetPagedStatisticsQuery, IEnumerable<StatisticsSummary>>
{
    public GetPagedStatisticsQueryHandler(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }

    public async Task<IEnumerable<StatisticsSummary>> Handle(GetPagedStatisticsQuery request, CancellationToken cancellationToken)
    {
        var userRepository = UnitOfWork.GetRepository<User>();
        var userStatistics = await userRepository.GetPagedAsync(
            request.Parameters.PageNumber, request.Parameters.PageSize,
            include: i => i.Include(s => s.Statistics).Include(r => r.Role));

        if (userStatistics is null)
            return Enumerable.Empty<StatisticsSummary>();

        var statisticsSummary = userStatistics.OrderByDescending(s => s.Statistics.CountOfExperience).Select(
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
