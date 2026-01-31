using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;

namespace HackerSpace.ServerManager.Core.Features.Bots.Query;

public record GetBotKeyByExternalIdQuery(ulong ExternalId) : IRequest<string>;

public sealed class GetBotKeyByExternalIdQueryHandler 
    : BaseFeature<Bot>, IRequestHandler<GetBotKeyByExternalIdQuery, string>
{
    public GetBotKeyByExternalIdQueryHandler
        (IUnitOfWork unitOfWork) : base(unitOfWork) { }

    public async Task<string> Handle
        (GetBotKeyByExternalIdQuery request, CancellationToken cancellationToken)
    {
        var bots = await Repository
            .FindAsync(b => b.ExternalId == request.ExternalId);
        var bot = bots?.FirstOrDefault() ?? throw new NotFoundException("Bot", request.ExternalId);
        return bot.Key;
    }
}
