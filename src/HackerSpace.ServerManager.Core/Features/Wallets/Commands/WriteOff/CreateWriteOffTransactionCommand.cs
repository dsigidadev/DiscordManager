using FluentValidation;

namespace HackerSpace.ServerManager.Core.Features.Wallets.Commands.WriteOff;

public record CreateWriteOffTransactionCommand(DealParameters Parameters) : IRequest<DealResult>;

public class CreateWriteOffTransactionCommandValidator : AbstractValidator<CreateWriteOffTransactionCommand>
{
    public CreateWriteOffTransactionCommandValidator()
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
