using HackerSpace.ServerManager.Core.Common.Interfaces;
using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;

namespace HackerSpace.ServerManager.Core.Features.Commands;

public record UpdateBotKeyCommand(ulong Id) : IRequest<string>;

public sealed class UpdateBotKeyCommandHandler : 
    BaseFeature<Bot>, IRequestHandler<UpdateBotKeyCommand, string>
{
    private readonly IKeyGenerator _keyGenerator;

    public UpdateBotKeyCommandHandler
        (IKeyGenerator keyGenerator,IUnitOfWork unitOfWork) : base(unitOfWork) 
            => _keyGenerator = keyGenerator;

    public async Task<string> Handle
        (UpdateBotKeyCommand request, CancellationToken cancellationToken)
    {
        var bot = await Repository.GetByIdAsync(request.Id);
        if(bot is null) throw new NotFoundException("Bot", request.Id);

        var newKey = _keyGenerator.Generate();
        bot.Key = newKey;
        Repository.Update(bot);
        await UnitOfWork.SaveChangesAsync();    
        return bot.Key;
    }
}
