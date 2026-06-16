using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Register
{
    public record RegisterCommandResponse(bool Success, string? ErrorMessage);
}
