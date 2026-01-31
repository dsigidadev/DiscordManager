using FluentValidation;
using HackerSpace.ServerManager.Domain.Entities;

namespace HackerSpace.ServerManager.Core.Features;

public record AddItemToInventoryCommand(ulong ItemId, ulong InventoryId, int Quantity = 1) : IRequest<ItemSummary>
{
    public InventorySlot IsInventorySlot()
        => new InventorySlot()
        {
            ItemId = ItemId,
            InventoryId = InventoryId,
            Quantity = Quantity
        };
}

public class AddItemToInventoryCommandValidator : AbstractValidator<AddItemToInventoryCommand>
{
    public AddItemToInventoryCommandValidator()
    {
        RuleFor(c => c.Quantity).LessThan(1000);
        RuleFor(c => c.ItemId).NotEmpty();
        RuleFor(c => c.InventoryId).NotEmpty();
    }
}


