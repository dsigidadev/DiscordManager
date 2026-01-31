using FluentValidation;

namespace HackerSpace.ServerManager.Core.Features.Users.Commands.CreateUser;

public record CreateUserCommand(UserInformation Information) : IRequest<ulong>;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(p => p.Information.UserId).NotEmpty();
        RuleFor(p => p.Information.GuildName).NotEmpty().MinimumLength(2);
        RuleFor(p => p.Information.GlobalName).NotEmpty().MinimumLength(2);
    }
}