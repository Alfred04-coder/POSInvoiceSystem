
using Microsoft.AspNetCore.Identity;
using POSInvoiceSystem.Models;

namespace POSInvoiceSystem.Helpers
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAsync(
            RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Admin", "Staff" };

            foreach (string role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        throw new Exception(
                            $"Failed to create role {role}: " +
                            string.Join(", ",
                                result.Errors.Select(e => e.Description)));
                    }
                }
            }
        }

        public static async Task SeedAdminAsync(
            UserManager<ApplicationUser> userManager,
            string adminPassword)
        {
            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new Exception(
                    "Admin password is not configured.");
            }

            string email = "admin@gmail.com";

            var admin = await userManager.FindByEmailAsync(email);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = "System Administrator",
                    IsActive = true,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(
                    admin, adminPassword);

                if (!result.Succeeded)
                {
                    throw new Exception(
                        "Failed to create administrator: " +
                        string.Join(", ",
                            result.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                var roleResult = await userManager.AddToRoleAsync(
                    admin, "Admin");

                if (!roleResult.Succeeded)
                {
                    throw new Exception(
                        "Failed to assign Admin role: " +
                        string.Join(", ",
                            roleResult.Errors.Select(e => e.Description)));
                }
            }
        }


        public static async Task ResetAdminPasswordAsync(
            UserManager<ApplicationUser> userManager,
            string adminPassword)
        {
            var admin = await userManager.FindByEmailAsync("admin@gmail.com");

            if (admin == null)
            {
                throw new Exception("Administrator account was not found.");
            }

            var token = await userManager.GeneratePasswordResetTokenAsync(admin);

            var result = await userManager.ResetPasswordAsync(
                admin,
                token,
                adminPassword);

            if (!result.Succeeded)
            {
                throw new Exception(
                    "Password reset failed: " +
                    string.Join(", ",
                        result.Errors.Select(e => e.Description)));
            }

            await userManager.ResetAccessFailedCountAsync(admin);
            await userManager.SetLockoutEndDateAsync(admin, null);
        }

    }
}
