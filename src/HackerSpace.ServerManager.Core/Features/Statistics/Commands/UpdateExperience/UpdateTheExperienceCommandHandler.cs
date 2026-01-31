using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace HackerSpace.ServerManager.Core.Features.Commands;

public sealed class UpdateTheExperienceCommandHandler
    : BaseFeature<Statistics>,IRequestHandler<UpdateTheExperienceCommand, bool>
{
    private readonly ILogger<UpdateTheExperienceCommandHandler> _logger;

    public UpdateTheExperienceCommandHandler(
        IUnitOfWork unitOfWork, 
        ILogger<UpdateTheExperienceCommandHandler> logger) : base(unitOfWork)
    {
        _logger = logger;
    }

    public async Task<bool> Handle(UpdateTheExperienceCommand request, CancellationToken cancellationToken)
    {
        var exsistInSystem = await ExsistInSystem(request.StatisticsId);
        if (!exsistInSystem)
            throw new NotFoundException("Statistics", request.StatisticsId);
        try
        {
            await UnitOfWork.BeginTransactionAsync();
            var statistics = await Repository.GetByIdAsync(request.StatisticsId);
            var updateStatisticsResult = statistics.UpdateExperience(request.CountOfExp);
            Repository.Update(statistics);
            var updateResult = await UnitOfWork.SaveChangesAsync();
            await UnitOfWork.CommitTransactionAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"{ex.Message}");
            await UnitOfWork.RollbackTransaction();
        }
        return false;
    }
    private async Task<bool> ExsistInSystem(ulong ustatisticsIdserId)
    {
        var statistics = await Repository.GetByIdAsync(ustatisticsIdserId);
        return statistics is not null;
    }
}
