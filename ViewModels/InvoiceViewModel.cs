
using System.ComponentModel.DataAnnotations;
using POSInvoiceSystem.Models;

namespace POSInvoiceSystem.ViewModels
{
    public class InvoiceViewModel
    {
        public int CompanyId { get; set; }

        [Required]
        public int BranchId { get; set; }

        public int? CustomerId { get; set; }

        public DateTime InvoiceDate { get; set; } = DateTime.Today;

        public DateTime? DueDate { get; set; }

        [Range(typeof(decimal), "0", "999999999")]
        public decimal Discount { get; set; } = 0;

        [Range(typeof(decimal), "0", "999999999")]
        public decimal TaxAmount { get; set; } = 0;

        public List<InvoiceItemViewModel> Items { get; set; }
            = new();

        // Dropdown data
        public List<Branch> Branches { get; set; } = new();

        public List<Customer> Customers { get; set; } = new();

        public List<Product> Products { get; set; } = new();
    }

    public class InvoiceItemViewModel
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, 1000000)]
        public int Quantity { get; set; }

        [Range(typeof(decimal), "0", "999999999")]
        public decimal Discount { get; set; } = 0;
    }
}
