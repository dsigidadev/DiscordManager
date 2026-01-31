using HackerSpace.ServerManager.Domain;
using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Core.Features;

public class AddItemToTheStoreCommandHandler 
    : BaseFeature<Store>, IRequestHandler<AddItemToTheStoreCommand, ItemInTheStore>
{
    private readonly IRepository<Item> _itemRepository;
    private readonly IRepository<Limitations> _limitationsRepository;

    public AddItemToTheStoreCommandHandler(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
        _itemRepository = unitOfWork.GetRepository<Item>();
        _limitationsRepository = unitOfWork.GetRepository<Limitations>();
    }

    public async Task<ItemInTheStore> Handle
        (AddItemToTheStoreCommand request, CancellationToken cancellationToken)
    {
        var item = await _itemRepository.GetByIdAsync(request.ItemId);
        if (item is null) throw new NotFoundException("Item", request.ItemId);
        
        var limitation = await _limitationsRepository.GetByIdAsync(request.LimitationId);
        if (limitation is null) throw new NotFoundException("Limitation", request.LimitationId);

        var storeItem = new Store()
        {
            ItemId = item.Id,
            LimitationsId = limitation.Id,
            AdditionalDescription = request.Description,
            Price = request.Price,
            QuantityToBuy = request.QuantityToBuy
        };

        await Repository.InsertAsync(storeItem);
        await UnitOfWork.SaveChangesAsync();

        return new ItemInTheStore()
        {
            ItemId = item.Id,
            Descriptions = request.Description,
            LimitationId = limitation.Id,
            Price = request.Price,
            QuantityToBuy = request.QuantityToBuy
        };      
    }
}
