using FluentValidation;

namespace HackerSpace.ServerManager.Core.Features.Wallets.Commands.Transfer;

public record CreateTransferTransactionCommand(DealParameters Parameters) : IRequest<DealResult>;
public class CreateTransferTransactionCommandValidator : AbstractValidator<CreateTransferTransactionCommand>
{
    public CreateTransferTransactionCommandValidator()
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