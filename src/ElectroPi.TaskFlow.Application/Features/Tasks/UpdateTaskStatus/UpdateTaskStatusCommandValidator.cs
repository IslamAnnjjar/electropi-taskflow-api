using FluentValidation;

namespace ElectroPi.TaskFlow.Application.Features.Tasks.UpdateTaskStatus;
public sealed class UpdateTaskStatusCommandValidator : AbstractValidator<UpdateTaskStatusCommand>
{
    public UpdateTaskStatusCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Status).IsInEnum().WithMessage("Status must be a valid value.");
    }
}
