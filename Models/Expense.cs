
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSInvoiceSystem.Models
{
    public class Expense
    {
        public int ExpenseId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int BranchId { get; set; }

        [Required]
        [StringLength(150)]
        public string ExpenseTitle { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }
        public int ExpenseCategoryId { get; set; }

        public ExpenseCategory ExpenseCategory { get; set; } = null!;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [StringLength(30)]
        public string PaymentMethod { get; set; } = "Cash";

        public DateTime ExpenseDate { get; set; } = DateTime.UtcNow;

        public string? UserId { get; set; }

        public Company Company { get; set; } = null!;

        public Branch Branch { get; set; } = null!;
    }
}
