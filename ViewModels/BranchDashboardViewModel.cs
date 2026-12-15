namespace POSInvoiceSystem.ViewModels
{
    public class BranchDashboardViewModel
    {
        public string CompanyName { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;

        public decimal TotalSales { get; set; }
        public decimal TodaySales { get; set; }

        public int TotalInvoices { get; set; }
        public decimal OutstandingInvoiceBalance { get; set; }

        public int TotalPurchases { get; set; }
        public decimal TotalPurchaseAmount { get; set; }
        public int PendingPurchases { get; set; }

        public decimal TotalExpenses { get; set; }

        public int TotalStockProducts { get; set; }
        public int LowStockProducts { get; set; }
        public decimal TotalQuantityInStock { get; set; }
    }
}