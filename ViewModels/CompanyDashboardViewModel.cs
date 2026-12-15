
namespace POSInvoiceSystem.ViewModels
{
    public class CompanyDashboardViewModel
    {
        public string CompanyName { get; set; } = string.Empty;

        public int TotalBranches { get; set; }

        public int? SelectedBranchId { get; set; }

        public string? SelectedBranchName { get; set; }

        public bool IsBranchView => SelectedBranchId.HasValue;

        public decimal TotalSales { get; set; }

        public decimal TodaySales { get; set; }

        public int TotalInvoices { get; set; }

        public decimal OutstandingInvoiceBalance { get; set; }

        public int TotalPurchases { get; set; }

        public decimal TotalPurchaseAmount { get; set; }

        public int PendingPurchases { get; set; }

        public decimal TotalExpenses { get; set; }

        public List<BranchSummaryViewModel> Branches { get; set; }
            = new List<BranchSummaryViewModel>();
    }

    public class BranchSummaryViewModel
    {
        public int BranchId { get; set; }

        public string BranchName { get; set; } = string.Empty;

        public string? Address { get; set; }

        public string? PhoneNumber { get; set; }

        public bool IsActive { get; set; }
    }
}
