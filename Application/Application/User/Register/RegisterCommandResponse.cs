using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.User.Register
{
    public record RegisterCommandResponse(bool Success, string? ErrorMessage);
}
