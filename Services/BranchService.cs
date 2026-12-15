
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;

namespace POSInvoiceSystem.Services
{
    public class BranchService : IBranchService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BranchService(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<List<Branch>> GetAllAsync()
        {
            return await _context.Branches
                .Include(b => b.Company)
                .AsNoTracking()
                .OrderBy(b => b.Company.CompanyName)
                .ThenBy(b => b.BranchName)
                .ToListAsync();
        }

        public async Task<List<Branch>> GetByCompanyAsync(int companyId)
        {
            return await _context.Branches
                .Include(b => b.Company)
                .Where(b => b.CompanyId == companyId)
                .AsNoTracking()
                .OrderBy(b => b.BranchName)
                .ToListAsync();
        }

        public async Task<Branch?> GetByIdAsync(int id)
        {
            return await _context.Branches
                .Include(b => b.Company)
                .FirstOrDefaultAsync(b => b.BranchId == id);
        }

        public async Task<bool> CreateAsync(Branch branch)
        {
            var companyExists = await _context.Companies
                .AnyAsync(c =>
                    c.CompanyId == branch.CompanyId &&
                    c.IsActive);

            if (!companyExists)
                return false;

            if (branch.IsMainBranch)
            {
                var existingMainBranch = await _context.Branches
                    .AnyAsync(b =>
                        b.CompanyId == branch.CompanyId &&
                        b.IsMainBranch);

                if (existingMainBranch)
                    return false;
            }

            _context.Branches.Add(branch);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IdentityResult> CreateWithManagerAsync(
            Branch branch,
            string managerFullName,
            string managerEmail,
            string managerPassword)
        {
            var companyExists = await _context.Companies
                .AnyAsync(c =>
                    c.CompanyId == branch.CompanyId &&
                    c.IsActive);

            if (!companyExists)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "InvalidCompany",
                    Description = "The selected business does not exist or is inactive."
                });
            }

            if (branch.IsMainBranch)
            {
                var existingMainBranch = await _context.Branches
                    .AnyAsync(b =>
                        b.CompanyId == branch.CompanyId &&
                        b.IsMainBranch);

                if (existingMainBranch)
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Code = "MainBranchExists",
                        Description = "This business already has a main branch."
                    });
                }
            }

            var normalizedEmail = managerEmail.Trim();

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Create the branch first so that its generated ID is available.
                _context.Branches.Add(branch);

                await _context.SaveChangesAsync();

                // Create the manager account and link it to the new branch.
                var manager = new ApplicationUser
                {
                    FullName = managerFullName.Trim(),
                    UserName = normalizedEmail,
                    Email = normalizedEmail,
                    CompanyId = branch.CompanyId,
                    BranchId = branch.BranchId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var createUserResult = await _userManager.CreateAsync(
                    manager,
                    managerPassword);

                if (!createUserResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return createUserResult;
                }

                // Assign the BranchManager role.
                var roleResult = await _userManager.AddToRoleAsync(
                    manager,
                    "BranchManager");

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

        public async Task<bool> UpdateAsync(Branch branch)
        {
            var existingBranch = await _context.Branches
                .FirstOrDefaultAsync(b =>
                    b.BranchId == branch.BranchId);

            if (existingBranch == null)
                return false;

            if (branch.IsMainBranch)
            {
                var anotherMainBranch = await _context.Branches
                    .AnyAsync(b =>
                        b.CompanyId == existingBranch.CompanyId &&
                        b.BranchId != branch.BranchId &&
                        b.IsMainBranch);

                if (anotherMainBranch)
                    return false;
            }

            existingBranch.BranchName = branch.BranchName;
            existingBranch.Address = branch.Address;
            existingBranch.PhoneNumber = branch.PhoneNumber;
            existingBranch.IsMainBranch = branch.IsMainBranch;
            existingBranch.IsActive = branch.IsActive;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var branch = await _context.Branches
                .FirstOrDefaultAsync(b => b.BranchId == id);

            if (branch == null)
                return false;

            branch.IsActive = false;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
