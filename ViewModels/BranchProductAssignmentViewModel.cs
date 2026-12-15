
using System.ComponentModel.DataAnnotations;
using POSInvoiceSystem.Models;

namespace POSInvoiceSystem.ViewModels
{
    public class BranchProductAssignmentViewModel
    {
        public int ProductId { get; set; }

        public int CompanyId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        [Display(Name = "Available branches")]
        public List<int> SelectedBranchIds { get; set; } = new();

        public List<Branch> Branches { get; set; } = new();
    }
}
