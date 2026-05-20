using FluentValidation;

namespace ElectroPi.TaskFlow.Application.Features.Projects.GetProjectById;
public sealed class GetProjectByIdQueryValidator : AbstractValidator<GetProjectByIdQuery>
{
    public GetProjectByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
