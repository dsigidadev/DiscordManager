using FluentValidation;

namespace HackerSpace.ServerManager.Core.Features.Commands;

public record UpdateTheExperienceCommand(ulong StatisticsId, uint CountOfExp) : IRequest<bool>;

public class UpdateTheExperienceCommandValidator : AbstractValidator<UpdateTheExperienceCommand>
{
    public UpdateTheExperienceCommandValidator()
    {
        RuleFor(x => x.StatisticsId).NotEmpty();
        RuleFor(x => x.CountOfExp).NotEmpty();
    }
}