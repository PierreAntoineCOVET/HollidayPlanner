using Domain.Authorizations;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.List
{
    public class ListUserQueryHandler : IRequestHandler<ListUsersQuery, IEnumerable<ListUsersResponse>>
    {
        private readonly UserManager<User> UserManager;

        public ListUserQueryHandler(UserManager<User> UserManager)
        {
            this.UserManager = UserManager;
        }

        public async Task<IEnumerable<ListUsersResponse>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
        {
            return await UserManager.Users
                .Select(u => new ListUsersResponse(u.Email!, u.DisplayName!))
                .ToListAsync(cancellationToken);
        }
    }
}
