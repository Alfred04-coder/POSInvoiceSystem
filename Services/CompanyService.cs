
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;

namespace POSInvoiceSystem.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CompanyService(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<List<Company>> GetAllAsync()
        {
            return await _context.Companies
                .AsNoTracking()
                .OrderBy(c => c.CompanyName)
                .ToListAsync();
        }

        public async Task<Company?> GetByIdAsync(int id)
        {
            return await _context.Companies
                .FirstOrDefaultAsync(c => c.CompanyId == id);
        }

        // Existing company creation method retained
        public async Task<bool> CreateAsync(Company company)
        {
            _context.Companies.Add(company);
            return await _context.SaveChangesAsync() > 0;
        }

        // Create a company and its first CompanyAdmin account
        public async Task<IdentityResult> CreateWithAdminAsync(
            Company company,
            string adminFullName,
            string adminEmail,
            string adminPassword)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                company.CompanyName = company.CompanyName.Trim();
                company.BusinessType = company.BusinessType.Trim();
                company.CreatedAt = DateTime.UtcNow;
                company.IsActive = true;

                _context.Companies.Add(company);

                await _context.SaveChangesAsync();

                var admin = new ApplicationUser
                {
                    UserName = adminEmail.Trim(),
                    Email = adminEmail.Trim(),
                    FullName = adminFullName.Trim(),
                    CompanyId = company.CompanyId,
                    BranchId = null,
                    IsActive = true,
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };

                var createResult = await _userManager.CreateAsync(
                    admin,
                    adminPassword);

                if (!createResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return createResult;
                }

                var roleResult = await _userManager.AddToRoleAsync(
                    admin,
                    "CompanyAdmin");

                if (!roleResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return roleResult;
                }

                await transaction.CommitAsync();

                return IdentityResult.Success;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Company company)
        {
            _context.Companies.Update(company);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var company = await GetByIdAsync(id);

            if (company == null)
                return false;

            company.IsActive = false;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
