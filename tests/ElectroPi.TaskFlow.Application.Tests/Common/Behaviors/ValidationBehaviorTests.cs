using ElectroPi.TaskFlow.Application.Common.Behaviors;
using ElectroPi.TaskFlow.Application.Features.Projects.CreateProject;
using ElectroPi.TaskFlow.Application.DTOs;
using FluentAssertions;
using FluentValidation;
using MediatR;
using Xunit;
using DomainValidationException = ElectroPi.TaskFlow.Domain.Exceptions.ValidationException;

namespace ElectroPi.TaskFlow.Application.Tests.Common.Behaviors;

public class ValidationBehaviorTests
{
    [Fact]
    public async Task Handle_ThrowsValidationException_WhenValidatorFails()
    {
        IEnumerable<IValidator<CreateProjectCommand>> validators = new[]
        {
            new CreateProjectCommandValidator(),
        };

        var behavior = new ValidationBehavior<CreateProjectCommand, ProjectDto>(validators);

        RequestHandlerDelegate<ProjectDto> next = () => Task.FromResult(new ProjectDto());

        var act = () => behavior.Handle(
            new CreateProjectCommand(string.Empty, null),
            next,
            CancellationToken.None);

        var assertion = await act.Should().ThrowAsync<DomainValidationException>();
        assertion.Which.Errors.Should().ContainKey(nameof(CreateProjectCommand.Name));
    }

    [Fact]
    public async Task Handle_InvokesNext_WhenValidationPasses()
    {
        var behavior = new ValidationBehavior<CreateProjectCommand, ProjectDto>(
            new[] { new CreateProjectCommandValidator() });

        var called = false;
        RequestHandlerDelegate<ProjectDto> next = () =>
        {
            called = true;
            return Task.FromResult(new ProjectDto { Name = "ok" });
        };

        var result = await behavior.Handle(
            new CreateProjectCommand("Valid name", null),
            next,
            CancellationToken.None);

        called.Should().BeTrue();
        result.Name.Should().Be("ok");
    }
}
