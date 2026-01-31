using HackerSpace.ServerManager.Domain;
using HackerSpace.ServerManager.Domain.Interfaces;

namespace HackerSpace.ServerManager.Core.Features;

public record class DeleteItemByIdCommand(ulong Id) : IRequest<ulong>;

public sealed class DeleteItemByIdCommandHandler 
    : BaseFeature<Item>, IRequestHandler<DeleteItemByIdCommand, ulong>
{
    public DeleteItemByIdCommandHandler(IUnitOfWork unitOfWork) 
        : base(unitOfWork)
    {
    }

    public async Task<ulong> Handle(DeleteItemByIdCommand request, CancellationToken cancellationToken)
    {
        var item = await Repository.GetByIdAsync(request.Id);
        if (item is null) throw new NotFoundException("Item", request.Id);

        Repository.Delete(item);
        await UnitOfWork.SaveChangesAsync();
        return item.Id; 
    }
}
