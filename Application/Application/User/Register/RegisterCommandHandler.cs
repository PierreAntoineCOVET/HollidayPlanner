using Application.User.Login;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.User.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterCommandResponse>
    {
        private readonly UserManager<IdentityUser> UserManager;

        public RegisterCommandHandler(UserManager<IdentityUser> userManager)
        {
            UserManager = userManager;
        }

        public async Task<RegisterCommandResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var user = new IdentityUser(request.UserName!);
            user.Email = request.Email;

            var result = await UserManager.CreateAsync(user, request.Password!);

            if (!result.Succeeded)
            {
                var failedResponse = new RegisterCommandResponse(false, string.Join(", ", result.Errors.Select(e => e.Description)));
                return failedResponse;
            }

            var response = new RegisterCommandResponse(true, null);
            return response;
        }
    }
}
