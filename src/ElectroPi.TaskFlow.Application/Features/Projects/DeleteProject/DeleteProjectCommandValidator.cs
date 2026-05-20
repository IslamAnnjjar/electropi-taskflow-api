using FluentValidation;

namespace ElectroPi.TaskFlow.Application.Features.Projects.DeleteProject;
public sealed class DeleteProjectCommandValidator : AbstractValidator<DeleteProjectCommand>
{
    public DeleteProjectCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
    }
}
