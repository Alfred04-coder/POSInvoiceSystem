
using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.Models
{
    public class Branch
    {
        public int BranchId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        [StringLength(150)]
        public string BranchName { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Address { get; set; }

        [StringLength(30)]
        public string? PhoneNumber { get; set; }

        public bool IsMainBranch { get; set; } = false;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Company Company { get; set; } = null!;

        public ICollection<ApplicationUser> Users { get; set; }
            = new List<ApplicationUser>();
    }
}
