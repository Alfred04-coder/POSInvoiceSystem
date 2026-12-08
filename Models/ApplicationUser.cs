
using Microsoft.AspNetCore.Identity;

namespace POSInvoiceSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public int? CompanyId { get; set; }

        public int? BranchId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
