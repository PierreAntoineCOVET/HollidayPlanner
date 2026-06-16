using Domain.Authorizations;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Users.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterCommandResponse>
    {
        private readonly UserManager<User> UserManager;

        public RegisterCommandHandler(UserManager<User> userManager)
        {
            UserManager = userManager;
        }

        public async Task<RegisterCommandResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var user = new User();
            user.Email = request.Email;
            user.UserName = request.Email;
            user.DisplayName = request.UserName;

            var result = await UserManager.CreateAsync(user, request.Password!);

            if (!result.Succeeded)
            {
                var failedResponse = new RegisterCommandResponse(false, string.Join(", ", result.Errors.Select(e => e.Description)));
                return failedResponse;
            }

            await UserManager.AddToRoleAsync(user, Role.User);

            var response = new RegisterCommandResponse(true, null);
            return response;
        }
    }
}
