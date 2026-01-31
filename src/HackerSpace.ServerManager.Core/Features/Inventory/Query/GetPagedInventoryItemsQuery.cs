using Calabonga.PagedListCore;
using HackerSpace.ServerManager.Domain;
using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HackerSpace.ServerManager.Core.Features;

public record GetPagedInventoryItemsQuery(
    ulong InventoryId, 
    int PageSize = 0, 
    int PageIndex = 6, 
    int IndexFrom = 0,
    bool External = false) : IRequest<UserInventory>;

public sealed class GetPagedInventoryItemsQueryHandler : BaseFeature<Inventory>, IRequestHandler<GetPagedInventoryItemsQuery, UserInventory>
{
    private readonly ILogger<GetPagedInventoryItemsQueryHandler> _logger;

    public GetPagedInventoryItemsQueryHandler(IUnitOfWork unitOfWork,
        ILogger<GetPagedInventoryItemsQueryHandler> logger)
        : base(unitOfWork) => (_logger) = (logger);

    public async Task<UserInventory> Handle(GetPagedInventoryItemsQuery request, CancellationToken cancellationToken)
    {
        var inventory = await Repository
            .GetFirstOrDefaultAsync(
                predicate: s => s.Id == request.InventoryId, 
                include: i 
                    => i.Include(s => s.Items)
                        .ThenInclude(i => i.Item))
            ?? throw new NotFoundException("Inventory", request.InventoryId);

        if (ItemsEmptyOrInventoryClosed(inventory, request.External))
            return new UserInventory() { NumberOfItems = 0, IsLocked = inventory.IsLocked };
        
        var pagedItems = PagedList.Create(
            inventory.Items.Select(item => new ItemSummary()
                {
                    Count = item.Quantity,
                    Description = item.Item.Description,
                    Price = item.Item.Price,
                    IconUrl = item.Item.IconUrl,
                    Rarity = item.Item.Rarity.Value,
                    Title = item.Item.Title,
                    Type = item.Item.Type.Value,
                    Properties = item.Item.Properties
                }), 
            request.PageIndex, 
            request.PageSize, 
            request.IndexFrom);
        
        UserInventory userInventory = new()
        {
            InventoryId = request.InventoryId,
            NumberOfItems = (uint)inventory.Items?.Count(),
            Slots = pagedItems ?? null,
            IsLocked = inventory.IsLocked
        };

        return userInventory;
    }

    private bool ItemsEmptyOrInventoryClosed(Inventory inventory, bool IsClosed)
        => !inventory.Items.Any() || (IsClosed && inventory.IsLocked);
}
