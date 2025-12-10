using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.User.Register
{
    public record RegisterCommand(string? UserName, string? Email, string? Password) : IRequest<RegisterCommandResponse>;
}
