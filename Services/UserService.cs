
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<List<ApplicationUser>> GetAllAsync()
        {
            return await _userManager.Users
                .AsNoTracking()
                .OrderBy(u => u.FullName)
                .ToListAsync();
        }

        public async Task<ApplicationUser?> GetByIdAsync(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }

        public async Task<bool> CreateAsync(UserViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Password) ||
                model.Password.Length < 8)
            {
                return false;
            }

            if (model.Role != "Employee")
                return false;

            var company = await _context.Companies
                .FirstOrDefaultAsync(c =>
                    c.CompanyId == model.CompanyId && c.IsActive);

            if (company == null)
                return false;

            var branch = await _context.Branches
                .FirstOrDefaultAsync(b =>
                    b.BranchId == model.BranchId &&
                    b.CompanyId == model.CompanyId &&
                    b.IsActive);

            if (branch == null)
                return false;

            var existingUser = await _userManager.FindByEmailAsync(
                model.Email);

            if (existingUser != null)
                return false;

            var user = new ApplicationUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                FullName = model.FullName.Trim(),
                CompanyId = model.CompanyId,
                BranchId = model.BranchId,
                IsActive = model.IsActive,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(
                user, model.Password);

            if (!result.Succeeded)
                return false;

            var roleResult = await _userManager.AddToRoleAsync(
                user, "Employee");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return false;
            }

            return true;
        }

        public async Task<bool> UpdateAsync(UserViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Id))
                return false;

            var user = await _userManager.FindByIdAsync(model.Id);

            if (user == null)
                return false;

            // Do not modify administrator accounts here.
            if (await _userManager.IsInRoleAsync(user, "Admin"))
                return false;

            var company = await _context.Companies
                .FirstOrDefaultAsync(c =>
                    c.CompanyId == model.CompanyId && c.IsActive);

            var branch = await _context.Branches
                .FirstOrDefaultAsync(b =>
                    b.BranchId == model.BranchId &&
                    b.CompanyId == model.CompanyId &&
                    b.IsActive);

            if (company == null || branch == null)
                return false;

            var existingUser = await _userManager.FindByEmailAsync(
                model.Email);

            if (existingUser != null && existingUser.Id != user.Id)
                return false;

            user.FullName = model.FullName.Trim();
            user.CompanyId = model.CompanyId;
            user.BranchId = model.BranchId;
            user.Email = model.Email.Trim();
            user.UserName = model.Email.Trim();
            user.IsActive = model.IsActive;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return false;

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                var token = await _userManager
                    .GeneratePasswordResetTokenAsync(user);

                var passwordResult = await _userManager.ResetPasswordAsync(
                    user, token, model.Password);

                if (!passwordResult.Succeeded)
                    return false;
            }

            return true;
        }

        public async Task<bool> DeactivateAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return false;

            // Protect administrator accounts.
            if (await _userManager.IsInRoleAsync(user, "Admin"))
                return false;

            user.IsActive = false;

            var result = await _userManager.UpdateAsync(user);

            return result.Succeeded;
        }



        public async Task<List<ApplicationUser>> GetStaffAsync()
        {
            var users = await _userManager.GetUsersInRoleAsync("Employee");

            return users
                .OrderBy(u => u.FullName)
                .ToList();
        }

        public async Task<List<Company>> GetActiveCompaniesAsync()
        {
            return await _context.Companies
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.CompanyName)
                .ToListAsync();
        }

        public async Task<List<Branch>> GetBranchesByCompanyAsync(int companyId)
        {
            return await _context.Branches
                .AsNoTracking()
                .Where(b =>
                    b.CompanyId == companyId &&
                    b.IsActive &&
                    b.Company.IsActive)
                .OrderBy(b => b.BranchName)
                .ToListAsync();
        }

    }
}
