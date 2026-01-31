using HackerSpace.ServerManager.Domain;
using HackerSpace.ServerManager.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HackerSpace.ServerManager.Core.Features;

public sealed class AddItemToInventoryCommandHandler : BaseFeature<Inventory>, IRequestHandler<AddItemToInventoryCommand, ItemSummary>
{
    private readonly ILogger<AddItemToInventoryCommandHandler> _logger;
    private readonly IRepository<Item> _itemRepository;
    
    public AddItemToInventoryCommandHandler(
        IUnitOfWork unitOfWork, 
        ILogger<AddItemToInventoryCommandHandler> logger) : base(unitOfWork)
    {
        _logger = logger;
        _itemRepository = UnitOfWork.GetRepository<Item>();
    }

    public async Task<ItemSummary> Handle(AddItemToInventoryCommand request, CancellationToken cancellationToken)
    {
        var transaction = await UnitOfWork.BeginTransactionAsync(false);
        try
        {

            var item = await ItemExsistInTheSystem(request.ItemId);

            var inventory = await Repository.GetFirstOrDefaultAsync(
                i => i.Id == request.InventoryId, 
                include: q => q.Include(i => i.Items),
                disableTracking: false)
                            ?? throw new NotFoundException("Inventory", request.InventoryId);
            
            var itemExsistInTheInventory = inventory.Items.Where(
                i => i.ItemId == request.ItemId)
                .SingleOrDefault();
            int itemsCount = 0;
            if(itemExsistInTheInventory is not null)
            {
                if (itemExsistInTheInventory.Item.IsUnique)
                    throw new OperationException("Add item", "Item is unique");
                var newCount = itemExsistInTheInventory.Quantity + request.Quantity;
                if (newCount < Item.MaximumQuantity)
                    itemExsistInTheInventory.Quantity += request.Quantity;
                else 
                    throw new OperationException("Add item", "Item is overflow");
                _logger.LogInformation($"Added item {request.ItemId} " +
                                       $"to the inventory {request.InventoryId } " +
                                       $"in quantity {request.Quantity}");
            }
            else
            {
                inventory.Items.Add(request.IsInventorySlot());
                _logger.LogInformation($"Added a new item {request.ItemId} " +
                                       $"to the inventory {request.InventoryId } " +
                                       $"in quantity {request.Quantity}");
            }

            Repository.Update(inventory);
            await UnitOfWork.SaveChangesAsync();
            await transaction.CommitAsync();
            return new ItemSummary()
            {
                Title = item.Title,
                Description = item.Description,
                Rarity = item.Rarity.Value,   
                Price = item.Price,
                Count = itemExsistInTheInventory is null ? request.Quantity : itemExsistInTheInventory.Quantity
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError($"Transaction error. " +
                             $"Error when adding an item {request.ItemId} " +
                             $"to inventory {request.InventoryId}  " +
                             $"in quantity {request.Quantity}");
            throw;
        }
    }
    
    private async Task<Item> ItemExsistInTheSystem(ulong itemId)
        => await _itemRepository.GetByIdAsync(itemId) 
            ?? throw new NotFoundException("Item", itemId);
}