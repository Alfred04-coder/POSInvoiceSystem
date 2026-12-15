
using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.ViewModels
{
    public class BranchViewModel
    {
        public int BranchId { get; set; }

        [Required(ErrorMessage = "Please select a business.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid business.")]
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

        // Initial Branch Manager account

        [Required(ErrorMessage = "Manager's full name is required.")]
        [StringLength(150)]
        [Display(Name = "Manager's Full Name")]
        public string ManagerFullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Manager's email is required.")]
        [EmailAddress]
        [Display(Name = "Manager's Email")]
        public string ManagerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Manager's password is required.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Password must be at least 8 characters.")]
        [DataType(DataType.Password)]
        [Display(Name = "Manager's Password")]
        public string ManagerPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm the manager's password.")]
        [Compare(nameof(ManagerPassword),
            ErrorMessage = "The passwords do not match.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string ConfirmManagerPassword { get; set; } = string.Empty;
    }
}
