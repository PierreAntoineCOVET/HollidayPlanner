using Application.Configuration;
using Domain.Authorizations;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace Application.Users.Login
{
    public class LoginQueryHandler : IRequestHandler<LoginQuery, string?>
    {
        private readonly UserManager<User> UserManager;
        private readonly IOptions<JwtOption> JwtOption;

        public LoginQueryHandler(UserManager<User> userManager, IOptions<JwtOption> jwtOption)
        {
            UserManager = userManager;
            JwtOption = jwtOption;
        }

        public async Task<string?> Handle(LoginQuery request, CancellationToken cancellationToken)
        {
            var user = await UserManager.FindByEmailAsync(request.Email!);

            if (user is null
                || !await UserManager.CheckPasswordAsync(user, request.Password!))
            {
                return null;
            }

            var roles = await UserManager.GetRolesAsync(user);

            List<Claim> claims =
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                ..roles.Select(role => new Claim(ClaimTypes.Role, role))
            ];

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtOption.Value.SecurityKey));

            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(JwtOption.Value.ExpirationInMin),
                SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256),
                Issuer = JwtOption.Value.Issuer,
                Audience = JwtOption.Value.Audience
            };

            var tokenHandler = new JsonWebTokenHandler();

            return tokenHandler.CreateToken(tokenDescriptor);
        }
    }
}
