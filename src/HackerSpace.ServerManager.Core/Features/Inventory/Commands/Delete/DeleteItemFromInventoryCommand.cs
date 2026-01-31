using HackerSpace.ServerManager.Domain;
using HackerSpace.ServerManager.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Core.Features;

public record DeleteItemFromInventoryCommand(ulong InventoryId, ulong ItemId, uint Count = 1) : IRequest<ItemSummary>;

public class DeleteItemFromInventoryCommandHandler
    : BaseFeature<Inventory>, IRequestHandler<DeleteItemFromInventoryCommand, ItemSummary>
{
    public DeleteItemFromInventoryCommandHandler(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }

    public async Task<ItemSummary> Handle(DeleteItemFromInventoryCommand request, CancellationToken cancellationToken)
    {
        var inventoryFromDb = await Repository.FindAsync
            (i => i.Id == request.InventoryId,include: q => q.Include(s => s.Items).ThenInclude(i => i.Item));
        var inventory = inventoryFromDb.SingleOrDefault()
            ?? throw new NotFoundException("Inventory", request.InventoryId);
        if (!inventory.Items.Any()) throw new NotFoundException("Items in inventory", request.InventoryId);

        var inventoryItem = inventory.Items.Where(i => i.ItemId == request.ItemId).SingleOrDefault();
        if (inventoryItem is null) throw new NotFoundException("Item in inventory", request.ItemId);
        if (inventoryItem.Quantity < request.Count) throw new ArgumentException($"{inventoryItem.Quantity} < {request.Count}");

        inventoryItem.Quantity -= (int)request.Count;
        if (inventoryItem.Quantity <= 0) inventory.Items.Remove(inventoryItem);

        Repository.Update(inventory);
        var result = await UnitOfWork.SaveChangesAsync();
        return new ItemSummary()
        {
            Count = inventoryItem.Quantity,
            Description = inventoryItem.Item.Description,
            Price = inventoryItem.Item.Price,
            Title = inventoryItem.Item.Title,
            Rarity = inventoryItem.Item.Rarity.Value
        };
    }
}