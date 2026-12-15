namespace POSInvoiceSystem.ViewModels
{
    public class EmployeeDashboardViewModel
    {
        public string CompanyName { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;

        public int TotalSalesCount { get; set; }
        public int TodaySalesCount { get; set; }

        public decimal TotalSalesAmount { get; set; }
        public decimal TodaySalesAmount { get; set; }

        public int TotalStockProducts { get; set; }
        public int LowStockProducts { get; set; }
        public decimal TotalQuantityInStock { get; set; }

        public List<EmployeeRecentSaleViewModel> RecentSales { get; set; }
            = new List<EmployeeRecentSaleViewModel>();
    }

    public class EmployeeRecentSaleViewModel
    {
        public int SaleId { get; set; }
        public string? SaleNumber { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime SaleDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}