using MediatR;

namespace Application.Users.Register
{
    public record RegisterCommand(string? UserName, string? Email, string? Password) : IRequest<RegisterCommandResponse>;
}
