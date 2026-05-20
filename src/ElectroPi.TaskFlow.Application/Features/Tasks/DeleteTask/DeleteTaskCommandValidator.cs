using FluentValidation;

namespace ElectroPi.TaskFlow.Application.Features.Tasks.DeleteTask;
public sealed class DeleteTaskCommandValidator : AbstractValidator<DeleteTaskCommand>
{
    public DeleteTaskCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
