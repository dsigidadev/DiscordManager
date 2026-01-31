using FluentValidation;
using MediatR;

namespace HackerSpace.ServerManager.Core.Features;

public record CreateBotCommand(ulong Id, string Name) : IRequest<string>;

public class CreateBotCommandValidator : AbstractValidator<CreateBotCommand>
{
    public CreateBotCommandValidator()
    {
        RuleFor(p => p.Id).NotEmpty();
        RuleFor(p => p.Name).NotEmpty().MinimumLength(2).MaximumLength(64);
    }
}
