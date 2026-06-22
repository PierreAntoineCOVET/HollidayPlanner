using Application.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Runtime;
using System.Text;
namespace Infrastructure.Startup
{
    public static class JwtValidationConfiguration
    {
        public static void AddJwtConfiguration(this IServiceCollection applicationBuilder, ConfigurationManager configurationManager)
        {

            var jwtOptionConfig = configurationManager.GetSection(JwtOption.Key);
            applicationBuilder.Configure<JwtOption>(jwtOptionConfig);

            var jwtOption = new JwtOption();
            jwtOptionConfig.Bind(jwtOption);

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOption.SecurityKey));

            applicationBuilder.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtOption.Issuer,

                        ValidateAudience = true,
                        ValidAudience = jwtOption.Audience,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = signingKey
                    };
                });
        }
    }
}
