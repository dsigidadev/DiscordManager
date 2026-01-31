using FluentValidation;
using HackerSpace.ServerManager.Domain;
using HackerSpace.ServerManager.Domain.Interfaces;

namespace HackerSpace.ServerManager.Core.Features;

public record class CreateItemCommand(ItemDetails ItemDetails) : IRequest<ulong>;

public sealed class CreateItemCommandHandler : BaseFeature<Item>, IRequestHandler<CreateItemCommand, ulong>
{
    public CreateItemCommandHandler(IUnitOfWork unitOfWork)
        : base(unitOfWork) { }

    public async Task<ulong> Handle(CreateItemCommand request, CancellationToken cancellationToken)
    {
        var exsist = await IsEntityExsistById(request.ItemDetails.Id);
        if (exsist)
            throw new Domain.Exceptions.OperationException(
                "Create",$"Entity {request.ItemDetails.Id} alredy exisist");

        await Repository.InsertAsync(request.ItemDetails.AsItem());
        await UnitOfWork.SaveChangesAsync();
        return request.ItemDetails.Id;
    }
}

public class CreateItemCommandValidator : AbstractValidator<CreateItemCommand>
{
    public CreateItemCommandValidator()
    {
        RuleFor(c => c.ItemDetails.Description).MaximumLength(256);
        RuleFor(c => c.ItemDetails.Title).MaximumLength(64).NotEmpty();
        RuleFor(c => c.ItemDetails.Rare).NotEmpty();
        RuleFor(c => c.ItemDetails.Type).NotEmpty();
        RuleFor(c => c.ItemDetails.Properties).NotEmpty();
    }
}


