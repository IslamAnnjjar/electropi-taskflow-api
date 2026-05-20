using MediatR;
using ElectroPi.TaskFlow.Application.DTOs;

namespace ElectroPi.TaskFlow.Application.Features.Auth.Register;
public sealed record RegisterCommand(
    string Email,
    string Password,
    string ConfirmPassword) : IRequest<AuthResponse>;
