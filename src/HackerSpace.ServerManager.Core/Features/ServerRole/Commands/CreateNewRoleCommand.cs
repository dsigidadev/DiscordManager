using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Core.Features.Commands;

public record CreateNewRoleCommand(ulong RoleId, string RoleName, int Level, string IconUrl = null) : IRequest<ulong>;

public class CreateNewRoleCommandValidator : AbstractValidator<CreateNewRoleCommand>
{
    public CreateNewRoleCommandValidator()
    {
        RuleFor(x => x.RoleName).NotEmpty().MinimumLength(2);
        RuleFor(x => x.RoleId).NotEmpty();
        RuleFor(x => x.Level).NotEmpty().GreaterThan(0);
    }
}