
using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.ViewModels
{
    public class CompanyViewModel
    {
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Business name is required.")]
        [StringLength(150)]
        [Display(Name = "Business Name")]
        public string CompanyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Business type is required.")]
        [StringLength(50)]
        [Display(Name = "Business Type")]
        public string BusinessType { get; set; } = "General";

        [StringLength(50)]
        [Display(Name = "Registration Number")]
        public string? RegistrationNumber { get; set; }

        [Phone]
        [StringLength(30)]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        public bool IsActive { get; set; } = true;

        // Initial Company Administrator details

        [Required(ErrorMessage = "Company administrator's full name is required.")]
        [StringLength(150)]
        [Display(Name = "Administrator's Full Name")]
        public string CompanyAdminFullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Company administrator's email is required.")]
        [EmailAddress]
        [StringLength(150)]
        [Display(Name = "Administrator's Email")]
        public string CompanyAdminEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Administrator's password is required.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Password must be at least 8 characters.")]
        [DataType(DataType.Password)]
        [Display(Name = "Administrator's Password")]
        public string CompanyAdminPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm the administrator's password.")]
        [Compare(nameof(CompanyAdminPassword),
            ErrorMessage = "The passwords do not match.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Administrator's Password")]
        public string ConfirmCompanyAdminPassword { get; set; } = string.Empty;
    }
}
