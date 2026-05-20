using MediatR;
using ElectroPi.TaskFlow.Application.DTOs;

namespace ElectroPi.TaskFlow.Application.Features.Auth.Login;
public sealed record LoginQuery(string Email, string Password) : IRequest<AuthResponse>;
