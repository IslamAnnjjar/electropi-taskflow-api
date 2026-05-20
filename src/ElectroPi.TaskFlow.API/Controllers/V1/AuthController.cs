using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ElectroPi.TaskFlow.API.Extensions;
using ElectroPi.TaskFlow.API.Routing;
using ElectroPi.TaskFlow.Application.Common.Wrappers;
using ElectroPi.TaskFlow.Application.DTOs;
using ElectroPi.TaskFlow.Application.Features.Auth.Login;
using ElectroPi.TaskFlow.Application.Features.Auth.Register;

namespace ElectroPi.TaskFlow.API.Controllers.V1;

[ApiVersion(ApiRoutes.V1.ApiVersion)]
[Route(ApiRoutes.V1.Auth.Controller)]
[AllowAnonymous]
[EnableRateLimiting(ApiConstants.AuthRateLimitPolicy)]
public sealed class AuthController : ApiControllerBase
{
    [HttpPost(ApiRoutes.V1.Auth.Register)]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Register(
        [FromBody] RegisterCommand command,
        CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(command, cancellationToken);
        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<AuthResponse>.Ok(response, "Registration successful."));
    }

    [HttpPost(ApiRoutes.V1.Auth.Login)]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login(
        [FromBody] LoginQuery query,
        CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(query, cancellationToken);
        return Ok(ApiResponse<AuthResponse>.Ok(response, "Login successful."));
    }
}
