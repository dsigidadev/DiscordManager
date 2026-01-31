using FluentValidation;
using HackerSpace.ServerManager.Core.Features.ViewModels;
using MediatR;

namespace HackerSpace.ServerManager.Core.Features.Wallets.Commands.Add;

public record CreateAnAddTransactionCommand(DealParameters Parameters) : IRequest<DealResult>;
public class CreateAnAddTransactionCommandValidator : AbstractValidator<CreateAnAddTransactionCommand>
{
    public CreateAnAddTransactionCommandValidator()
    {
        RuleFor(command => command.Parameters.Amount)
            .NotEmpty()
            .GreaterThan(0)
            .LessThan(9999);
        RuleFor(command => command.Parameters.Receiver)
            .NotEmpty();
        RuleFor(command => command.Parameters.Sender)
            .NotEmpty();
        RuleFor(command => command.Parameters.Description)
            .MaximumLength(256);
    }
}
