using FluentValidation;

namespace HackerSpace.ServerManager.Core.Features;

public record AddItemToTheStoreCommand(ulong ItemId, 
    string Description, 
    decimal Price,
    ulong LimitationId = 1,
    uint QuantityToBuy = 1) : IRequest<ItemInTheStore>;

public class AddItemToTheStoreCommandValidator : AbstractValidator<AddItemToTheStoreCommand>
{
    public AddItemToTheStoreCommandValidator()
    {
        RuleFor(s => s.Description).MaximumLength(128).MinimumLength(2);
        RuleFor(s => s.ItemId).NotEmpty();
        RuleFor(s => s.LimitationId).NotEmpty();
    }
}
