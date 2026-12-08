using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.Models
{
    public class ExpenseCategory
    {
        public int ExpenseCategoryId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public Company Company { get; set; } = null!;
    }
}