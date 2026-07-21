using ERPSystem.Identity.Constants;
using ERPSystem.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem.Identity.Seed
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<ApplicationRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var role in new[] {IdentityRoles.SuperAdmin, IdentityRoles.Admin, IdentityRoles.User})
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new ApplicationRole(role));
                }
            }

            const string superAdminEmail = "superadmin@erpsystem.local";
            if (await userManager.FindByEmailAsync(superAdminEmail) is null)
            {
                var superAdmin = new ApplicationUser
                {
                    UserName = superAdminEmail,
                    Email = superAdminEmail,
                    FullName = "System Super Admin",
                    EmailConfirmed = false
                };
                var result = await userManager.CreateAsync(superAdmin, "ChangeMe#1234");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(superAdmin, IdentityRoles.SuperAdmin);
                }
            }

        }
    }
}
