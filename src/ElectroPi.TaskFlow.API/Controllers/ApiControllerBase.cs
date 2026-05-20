using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ElectroPi.TaskFlow.API.Controllers;
[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    private ISender? _mediator;
    protected ISender Mediator =>
        _mediator ??= HttpContext.RequestServices.GetService<ISender>()
            ?? throw new InvalidOperationException(
                $"{nameof(ISender)} has not been registered with the DI container.");
}
