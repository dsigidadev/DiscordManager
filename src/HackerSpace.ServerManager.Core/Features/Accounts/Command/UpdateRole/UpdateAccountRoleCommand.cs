using FluentValidation;
using HackerSpace.ServerManager.Domain.Enums;

namespace HackerSpace.ServerManager.Core.Features.Accounts.Command.UpdateRole;

public record UpdateAccountRoleCommand(ulong AccountId, Roles Role) : IRequest<ulong>;

public class UpdateAccountRoleCommandValidator : AbstractValidator<UpdateAccountRoleCommand>
{
    public UpdateAccountRoleCommandValidator()
    {
        RuleFor(a => a.AccountId).NotEmpty();
        RuleFor(a => a.Role).NotEmpty();
    }
}
