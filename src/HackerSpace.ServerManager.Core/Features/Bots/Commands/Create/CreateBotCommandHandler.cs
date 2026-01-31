using HackerSpace.ServerManager.Core.Common.Interfaces;
using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;

namespace HackerSpace.ServerManager.Core.Features.Bots;

public sealed class CreateBotCommandHandler 
    : BaseFeature<Bot>, IRequestHandler<CreateBotCommand, string>
{
    private readonly IKeyGenerator _keyGenerator;
    
    public CreateBotCommandHandler
        (IUnitOfWork unitOfWork, IKeyGenerator keyGenerator) : base(unitOfWork) 
        => _keyGenerator = keyGenerator;

    public async Task<string> Handle
        (CreateBotCommand request, CancellationToken cancellationToken)
    {
        var exsistingBot = await Repository.FindAsync(b => b.ExternalId == request.Id);
        if (exsistingBot.Any())
            throw new InvalidOperationException("Bot exsist in the system");


        string botKey = _keyGenerator.Generate();
        Bot newBot = new()
        {
            ExternalId = request.Id,
            Key = botKey,
            Name = request.Name
        };

        await Repository.InsertAsync(newBot);
        await UnitOfWork.SaveChangesAsync();

        return botKey;
    }
}
