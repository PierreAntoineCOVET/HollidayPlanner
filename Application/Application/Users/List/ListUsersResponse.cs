using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.List
{
    public record ListUsersResponse(string Email, string DisplayName);
}
