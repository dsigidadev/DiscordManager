using HackerSpace.ServerManager.Domain;
using HackerSpace.ServerManager.Domain.Interfaces;

namespace HackerSpace.ServerManager.Core.Features;

public record LockInventoryCommand(ulong inventoryId, bool state) : IRequest<ulong>;

public sealed class LockInventoryCommandHandler : BaseFeature<Inventory>, IRequestHandler<LockInventoryCommand, ulong>
{
    public LockInventoryCommandHandler(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }

    public async Task<ulong> Handle(LockInventoryCommand request, CancellationToken cancellationToken)
    {
        var inventoryFromDb = await Repository
            .GetFirstOrDefaultAsync(
                predicate: i => i.Id == request.inventoryId, 
                disableTracking: false) 
                              ?? throw new NotFoundException("Inventory", request.inventoryId);

        inventoryFromDb.IsLocked = request.state;
        Repository.Update(inventoryFromDb);
        await UnitOfWork.SaveChangesAsync(cancellationToken);
        return inventoryFromDb.Id;
    }
}