using HackerSpace.ServerManager.Domain;
using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Core.Features;

public record DeleteItemFromTheStoreCommand(ulong Id) : IRequest<ulong>;

public sealed class DeleteItemFromTheStoreCommandHandler 
    : BaseFeature<Store>, IRequestHandler<DeleteItemFromTheStoreCommand, ulong>
{
    public DeleteItemFromTheStoreCommandHandler
        (IUnitOfWork unitOfWork) : base(unitOfWork) { }

    public async Task<ulong> Handle(DeleteItemFromTheStoreCommand request, CancellationToken cancellationToken)
    {
        var itemInTheShop = await Repository.GetByIdAsync(request.Id);
        if(itemInTheShop is null) throw new NotFoundException("Item in the shop", request.Id);

        Repository.Delete(itemInTheShop);
        await UnitOfWork.SaveChangesAsync();    
        return itemInTheShop.Id;
    }
}
