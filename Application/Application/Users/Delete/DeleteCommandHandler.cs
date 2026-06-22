using Domain.Authorizations;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Users.Delete
{
    public class DeleteCommandHandler : IRequestHandler<DeleteCommand, bool>
    {
        private readonly UserManager<User> UserManager;

        public DeleteCommandHandler(UserManager<User> userManager)
        {
            UserManager = userManager;
        }

        public async Task<bool> Handle(DeleteCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                var result = true;

                foreach (var user in UserManager.Users.ToList())
                {
                    var deleteResult = await UserManager.DeleteAsync(user);
                    result &= deleteResult.Succeeded;
                }

                return result;
            }
            else
            {
                var user = await UserManager.FindByEmailAsync(request.Email);

                if (user == null)
                {
                    return false;
                }

                var deleteResult = await UserManager.DeleteAsync(user);

                return deleteResult.Succeeded;
            }
        }
    }
}
