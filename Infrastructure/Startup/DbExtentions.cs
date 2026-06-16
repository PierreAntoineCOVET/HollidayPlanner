using Application.Configuration;
using Domain.Authorizations;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistance;

namespace Infrastructure.Startup
{
    public static class DbExtentions
    {
        public static async Task ApplyMigrations(this IApplicationBuilder applicationBuilder)
        {
            using (var scope = applicationBuilder.ApplicationServices.CreateScope())
            using (var context = scope.ServiceProvider.GetRequiredService<AppDbContext>())
            {
                await context.Database.MigrateAsync();
            }
        }

        public static async Task SeedDb(this IApplicationBuilder applicationBuilder)
        {
            using (var scope = applicationBuilder.ApplicationServices.CreateScope())
            using (var context = scope.ServiceProvider.GetRequiredService<AppDbContext>())
            {
                var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

                using (var transaction = context.Database.BeginTransaction())
                {
                    await SeedRoles(scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>());

                    await SeedUsers(scope.ServiceProvider.GetRequiredService<UserManager<User>>(), configuration);

                    await transaction.CommitAsync();
                }
            }
        }

        private static async Task SeedUsers(UserManager<User> userManager, IConfiguration configuration)
        {
            var defaultUsers = configuration.GetSection(SeededUserOption.Key).Get<SeededUserOption[]>();

            if (defaultUsers is null
                || defaultUsers.Length == 0)
            {
                return;
            }

            var existingUsers = await userManager.Users
                .Select(user => user.Email)
                .ToListAsync();

            var missingUsers = defaultUsers
                .Select(user => user.Email)
                .Except(existingUsers)
                .ToList();

            foreach (var missingUser in missingUsers)
            {
                var seededUser = defaultUsers.SingleOrDefault(user => user.UserName == missingUser);

                if (seededUser is null)
                {
                    throw new Exception($"Cannot find user {missingUser} in the list of seeded users.");
                }

                var user = new User();
                user.Email = seededUser.Email;
                user.UserName = seededUser.Email;
                user.DisplayName = seededUser.UserName;

                var result = await userManager.CreateAsync(user, seededUser.Password);

                if (!result.Succeeded)
                {
                    throw new Exception(string.Join(", ", result.Errors));
                }

                result = await userManager.AddToRoleAsync(user, Role.Administrator);

                if (!result.Succeeded)
                {
                    throw new Exception(string.Join(", ", result.Errors));
                }
            }
        }

        private static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            var existingRoles = await roleManager.Roles
                .Select(role => role.Name!)
                .ToListAsync();

            var missingRoles = Role.PossibleRoles
                .Except(existingRoles)
                .ToList();

            foreach (var role in missingRoles)
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));

                if (!result.Succeeded)
                {
                    throw new Exception(string.Join(", ", result.Errors));
                }
            }
        }
    }
}
