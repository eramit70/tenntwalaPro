using Microsoft.AspNetCore.Identity;
using APSRA.Domain.Entities;
using APSRA.Infrastructure.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace APSRA.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<Guid>> roleManager)
        {
            // Seed Roles
            string[] roleNames = { "PlatformAdmin", "CompanyAdmin", "CompanyStaff" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
                }
            }

            // Seed Platform Admin
            var adminEmail = "admin@apsra.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Platform Administrator",
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@apsra123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "PlatformAdmin");
                }
            }
        }
    }
}
