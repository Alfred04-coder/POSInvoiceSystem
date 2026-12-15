
using Microsoft.AspNetCore.Identity;
using POSInvoiceSystem.Models;

namespace POSInvoiceSystem.Helpers
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAsync(
            RoleManager<IdentityRole> roleManager)
        {
            string[] roles =
            {
                "Admin",
                "CompanyAdmin",
                "BranchManager",
                "Employee",
                "Staff"
            };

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

            const string email = "admin@gmail.com";

            var admin = await userManager.FindByEmailAsync(email);

            // Create the system administrator only if the account
            // does not already exist.
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = "System Administrator",
                    IsActive = true,
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(
                    admin,
                    adminPassword);

                if (!result.Succeeded)
                {
                    throw new Exception(
                        "Failed to create administrator: " +
                        string.Join(", ",
                            result.Errors.Select(e => e.Description)));
                }
            }

            // Ensure the system administrator has the Admin role.
            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                var roleResult = await userManager.AddToRoleAsync(
                    admin,
                    "Admin");

                if (!roleResult.Succeeded)
                {
                    throw new Exception(
                        "Failed to assign Admin role: " +
                        string.Join(", ",
                            roleResult.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}
