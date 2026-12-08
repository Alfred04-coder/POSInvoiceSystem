
using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.ViewModels
{
    public class BranchViewModel
    {
        public int BranchId { get; set; }

        [Required(ErrorMessage = "Please select a business.")]
        [Display(Name = "Business")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Branch name is required.")]
        [StringLength(150)]
        [Display(Name = "Branch Name")]
        public string BranchName { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Address { get; set; }

        [Phone]
        [StringLength(30)]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Main Branch")]
        public bool IsMainBranch { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
