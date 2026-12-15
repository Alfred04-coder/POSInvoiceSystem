
using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.ViewModels
{
    public class UserViewModel
    {
        public string? Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(150)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Password must be at least 8 characters.")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Please select a business.")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Please select a branch.")]
        public int BranchId { get; set; }

        [Required(ErrorMessage = "Please select a role.")]
        public string Role { get; set; } = "Employee";

        public bool IsActive { get; set; } = true;
    }
}
