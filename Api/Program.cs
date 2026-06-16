using Application.Configuration;
using Infrastructure.Middleware;
using Infrastructure.Startup;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Persistance;

namespace Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddOpenApi();

            builder.Services.AddAuthorization();
            builder.Services.AddJwtConfiguration(builder.Configuration);

            builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("PgSql")));

            builder.Services.AddIdentityConfiguration();

            builder.Services.AddMediatR();

            builder.Services.Configure<JwtOption>(
                builder.Configuration.GetSection(JwtOption.Key));

            builder.Services.AddTransient<ExceptionMiddleware>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                await app.ApplyMigrations();

                await app.SeedDb();
            }

            app.UseAuthorization();

            app.UseMiddleware<ExceptionMiddleware>();

            app.MapControllers();

            app.Run();
        }
    }
}
