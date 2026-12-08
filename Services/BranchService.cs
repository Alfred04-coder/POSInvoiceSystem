
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;

namespace POSInvoiceSystem.Services
{
    public class BranchService : IBranchService
    {
        private readonly ApplicationDbContext _context;

        public BranchService(ApplicationDbContext context)
        {
            _context = context;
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
                .AnyAsync(c => c.CompanyId == branch.CompanyId && c.IsActive);

            if (!companyExists)
                return false;

            if (branch.IsMainBranch)
            {
                var existingMainBranch = await _context.Branches
                    .AnyAsync(b => b.CompanyId == branch.CompanyId
                                && b.IsMainBranch);

                if (existingMainBranch)
                    return false;
            }

            _context.Branches.Add(branch);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateAsync(Branch branch)
        {
            var existingBranch = await _context.Branches
                .FirstOrDefaultAsync(b => b.BranchId == branch.BranchId);

            if (existingBranch == null)
                return false;

            if (branch.IsMainBranch)
            {
                var anotherMainBranch = await _context.Branches
                    .AnyAsync(b => b.CompanyId == existingBranch.CompanyId
                                && b.BranchId != branch.BranchId
                                && b.IsMainBranch);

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
