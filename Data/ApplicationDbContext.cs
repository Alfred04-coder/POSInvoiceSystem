using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Models;
using System.Reflection.Emit;

namespace POSInvoiceSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Database tables
        public DbSet<Company> Companies { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductStock> ProductStocks { get; set; }
        public DbSet<StockTransaction> StockTransactions { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseItem> PurchaseItems { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<ExpenseCategory> ExpenseCategories { get; set; }
        public DbSet<PurchasePayment> PurchasePayments { get; set; }
        public DbSet<BranchProduct> BranchProducts { get; set; }
 

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Composite alternate keys for business data isolation

            builder.Entity<Branch>()
                .HasAlternateKey(b => new { b.CompanyId, b.BranchId });

            builder.Entity<Category>()
                .HasAlternateKey(c => new { c.CompanyId, c.CategoryId });

            builder.Entity<Product>()
                .HasAlternateKey(p => new { p.CompanyId, p.ProductId });

            builder.Entity<Supplier>()
                .HasAlternateKey(s => new { s.CompanyId, s.SupplierId });

            builder.Entity<Customer>()
                .HasAlternateKey(c => new { c.CompanyId, c.CustomerId });

            builder.Entity<Purchase>()
                .HasAlternateKey(p => new { p.CompanyId, p.PurchaseId });

            builder.Entity<Sale>()
                .HasAlternateKey(s => new { s.CompanyId, s.SaleId });

            builder.Entity<Invoice>()
                .HasAlternateKey(i => new { i.CompanyId, i.InvoiceId });

            builder.Entity<ExpenseCategory>()
                .HasAlternateKey(c => new
                {
                    c.CompanyId,
                    c.ExpenseCategoryId
                });

            // Company - Branch
            builder.Entity<Branch>()
                .HasOne(b => b.Company)
                .WithMany(c => c.Branches)
                .HasForeignKey(b => b.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Company - Users
            builder.Entity<ApplicationUser>()
                .HasOne<Company>()
                .WithMany(c => c.Users)
                .HasForeignKey(u => u.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Branch - Users
            builder.Entity<ApplicationUser>()
                .HasOne<Branch>()
                .WithMany(b => b.Users)
                .HasForeignKey(u => new { u.CompanyId, u.BranchId })
                .HasPrincipalKey(b => new { b.CompanyId, b.BranchId })
                .OnDelete(DeleteBehavior.Restrict);

            // Company - Categories
            builder.Entity<Category>()
                .HasOne(c => c.Company)
                .WithMany()
                .HasForeignKey(c => c.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Company - Products
            builder.Entity<Product>()
                .HasOne(p => p.Company)
                .WithMany()
                .HasForeignKey(p => p.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Category - Products
            builder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => new { p.CompanyId, p.CategoryId })
                .HasPrincipalKey(c => new { c.CompanyId, c.CategoryId })
                .OnDelete(DeleteBehavior.Restrict);

            // ProductStock - Branch
            builder.Entity<ProductStock>()
                .HasOne(s => s.Branch)
                .WithMany()
                .HasForeignKey(s => new { s.CompanyId, s.BranchId })
                .HasPrincipalKey(b => new { b.CompanyId, b.BranchId })
                .OnDelete(DeleteBehavior.Restrict);

            // ProductStock - Product
            builder.Entity<ProductStock>()
                .HasOne(s => s.Product)
                .WithMany()
                .HasForeignKey(s => new { s.CompanyId, s.ProductId })
                .HasPrincipalKey(p => new { p.CompanyId, p.ProductId })
                .OnDelete(DeleteBehavior.Restrict);

            // ProductStock - Company
            builder.Entity<ProductStock>()
                .HasOne(s => s.Company)
                .WithMany()
                .HasForeignKey(s => s.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // One stock record per product per branch
            builder.Entity<ProductStock>()
                .HasIndex(s => new
                {
                    s.CompanyId,
                    s.BranchId,
                    s.ProductId
                })
                .IsUnique();

            // StockTransaction - Company
            builder.Entity<StockTransaction>()
                .HasOne(t => t.Company)
                .WithMany()
                .HasForeignKey(t => t.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // StockTransaction - Branch
            builder.Entity<StockTransaction>()
                .HasOne(t => t.Branch)
                .WithMany()
                .HasForeignKey(t => new { t.CompanyId, t.BranchId })
                .HasPrincipalKey(b => new { b.CompanyId, b.BranchId })
                .OnDelete(DeleteBehavior.Restrict);

            // StockTransaction - Product
            builder.Entity<StockTransaction>()
                .HasOne(t => t.Product)
                .WithMany()
                .HasForeignKey(t => new { t.CompanyId, t.ProductId })
                .HasPrincipalKey(p => new { p.CompanyId, p.ProductId })
                .OnDelete(DeleteBehavior.Restrict);

            // Customer - Company
            builder.Entity<Customer>()
                .HasOne(c => c.Company)
                .WithMany()
                .HasForeignKey(c => c.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Supplier - Company
            builder.Entity<Supplier>()
                .HasOne(s => s.Company)
                .WithMany()
                .HasForeignKey(s => s.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Purchase - Company
            builder.Entity<Purchase>()
                .HasOne(p => p.Company)
                .WithMany()
                .HasForeignKey(p => p.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Purchase - Branch
            builder.Entity<Purchase>()
                .HasOne(p => p.Branch)
                .WithMany()
                .HasForeignKey(p => new { p.CompanyId, p.BranchId })
                .HasPrincipalKey(b => new { b.CompanyId, b.BranchId })
                .OnDelete(DeleteBehavior.Restrict);

            // Purchase - Supplier
            builder.Entity<Purchase>()
                .HasOne(p => p.Supplier)
                .WithMany()
                .HasForeignKey(p => new { p.CompanyId, p.SupplierId })
                .HasPrincipalKey(s => new { s.CompanyId, s.SupplierId })
                .OnDelete(DeleteBehavior.Restrict);

            // PurchaseItem - Purchase
            builder.Entity<PurchaseItem>()
                .HasOne(i => i.Purchase)
                .WithMany(p => p.Items)
                .HasForeignKey(i => new { i.CompanyId, i.PurchaseId })
                .HasPrincipalKey(p => new { p.CompanyId, p.PurchaseId })
                .OnDelete(DeleteBehavior.Restrict);

            // PurchaseItem - Product
            builder.Entity<PurchaseItem>()
                .HasOne(i => i.Product)
                .WithMany()
                .HasForeignKey(i => new { i.CompanyId, i.ProductId })
                .HasPrincipalKey(p => new { p.CompanyId, p.ProductId })
                .OnDelete(DeleteBehavior.Restrict);

            // Sale - Company
            builder.Entity<Sale>()
                .HasOne(s => s.Company)
                .WithMany()
                .HasForeignKey(s => s.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Sale - Branch
            builder.Entity<Sale>()
                .HasOne(s => s.Branch)
                .WithMany()
                .HasForeignKey(s => new { s.CompanyId, s.BranchId })
                .HasPrincipalKey(b => new { b.CompanyId, b.BranchId })
                .OnDelete(DeleteBehavior.Restrict);

            // Sale - Customer
            builder.Entity<Sale>()
                .HasOne(s => s.Customer)
                .WithMany()
                .HasForeignKey(s => new { s.CompanyId, s.CustomerId })
                .HasPrincipalKey(c => new { c.CompanyId, c.CustomerId })
                .OnDelete(DeleteBehavior.Restrict);

            // SaleItem - Sale
            builder.Entity<SaleItem>()
                .HasOne(i => i.Sale)
                .WithMany(s => s.Items)
                .HasForeignKey(i => new { i.CompanyId, i.SaleId })
                .HasPrincipalKey(s => new { s.CompanyId, s.SaleId })
                .OnDelete(DeleteBehavior.Restrict);

            // SaleItem - Product
            builder.Entity<SaleItem>()
                .HasOne(i => i.Product)
                .WithMany()
                .HasForeignKey(i => new { i.CompanyId, i.ProductId })
                .HasPrincipalKey(p => new { p.CompanyId, p.ProductId })
                .OnDelete(DeleteBehavior.Restrict);

            // Invoice - Company
            builder.Entity<Invoice>()
                .HasOne(i => i.Company)
                .WithMany()
                .HasForeignKey(i => i.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Invoice - Branch
            builder.Entity<Invoice>()
                .HasOne(i => i.Branch)
                .WithMany()
                .HasForeignKey(i => new { i.CompanyId, i.BranchId })
                .HasPrincipalKey(b => new { b.CompanyId, b.BranchId })
                .OnDelete(DeleteBehavior.Restrict);

            // Invoice - Sale
            // SaleId is optional for independent invoices.
            builder.Entity<Invoice>()
                .HasOne(i => i.Sale)
                .WithOne()
                .HasForeignKey<Invoice>(i => new
                {
                    i.CompanyId,
                    i.SaleId
                })
                .HasPrincipalKey<Sale>(s => new
                {
                    s.CompanyId,
                    s.SaleId
                })
                .OnDelete(DeleteBehavior.Restrict);

            // InvoiceItem - Invoice
            builder.Entity<InvoiceItem>()
                .HasOne(i => i.Invoice)
                .WithMany(i => i.Items)
                .HasForeignKey(i => new
                {
                    i.CompanyId,
                    i.InvoiceId
                })
                .HasPrincipalKey(i => new
                {
                    i.CompanyId,
                    i.InvoiceId
                })
                .OnDelete(DeleteBehavior.Restrict);

            // InvoiceItem - Product
            builder.Entity<InvoiceItem>()
                .HasOne(i => i.Product)
                .WithMany()
                .HasForeignKey(i => new
                {
                    i.CompanyId,
                    i.ProductId
                })
                .HasPrincipalKey(p => new
                {
                    p.CompanyId,
                    p.ProductId
                })
                .OnDelete(DeleteBehavior.Restrict);

            // Invoice - Customer
            // CustomerId is optional for walk-in invoices.
            builder.Entity<Invoice>()
                .HasOne(i => i.Customer)
                .WithMany()
                .HasForeignKey(i => new
                {
                    i.CompanyId,
                    i.CustomerId
                })
                .HasPrincipalKey(c => new
                {
                    c.CompanyId,
                    c.CustomerId
                })
                .OnDelete(DeleteBehavior.Restrict);

            // Payment - Company
            builder.Entity<Payment>()
                .HasOne(p => p.Company)
                .WithMany()
                .HasForeignKey(p => p.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Payment - Invoice
            builder.Entity<Payment>()
                .HasOne(p => p.Invoice)
                .WithMany(i => i.Payments)
                .HasForeignKey(p => new
                {
                    p.CompanyId,
                    p.InvoiceId
                })
                .HasPrincipalKey(i => new
                {
                    i.CompanyId,
                    i.InvoiceId
                })
                .OnDelete(DeleteBehavior.Restrict);

            // ExpenseCategory - Company
            builder.Entity<ExpenseCategory>()
                .HasOne(c => c.Company)
                .WithMany()
                .HasForeignKey(c => c.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Expense - Company
            builder.Entity<Expense>()
                .HasOne(e => e.Company)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Expense - Branch
            builder.Entity<Expense>()
                .HasOne(e => e.Branch)
                .WithMany()
                .HasForeignKey(e => new
                {
                    e.CompanyId,
                    e.BranchId
                })
                .HasPrincipalKey(b => new
                {
                    b.CompanyId,
                    b.BranchId
                })
                .OnDelete(DeleteBehavior.Restrict);

            // Expense - ExpenseCategory
            builder.Entity<Expense>()
                .HasOne(e => e.ExpenseCategory)
                .WithMany()
                .HasForeignKey(e => new
                {
                    e.CompanyId,
                    e.ExpenseCategoryId
                })
                .HasPrincipalKey(c => new
                {
                    c.CompanyId,
                    c.ExpenseCategoryId
                })
                .OnDelete(DeleteBehavior.Restrict);


            builder.Entity<PurchasePayment>()
               .HasOne(p => p.Company)
               .WithMany()
               .HasForeignKey(p => p.CompanyId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PurchasePayment>()
                .HasOne(p => p.Purchase)
                .WithMany(p => p.Payments)
                .HasForeignKey(p => p.PurchaseId)
                .OnDelete(DeleteBehavior.Restrict);


            // BranchProduct - Company
            builder.Entity<BranchProduct>()
                .HasOne(bp => bp.Company)
                .WithMany()
                .HasForeignKey(bp => bp.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // BranchProduct - Branch
            builder.Entity<BranchProduct>()
                .HasOne(bp => bp.Branch)
                .WithMany()
                .HasForeignKey(bp => new
                {
                    bp.CompanyId,
                    bp.BranchId
                })
                .HasPrincipalKey(b => new
                {
                    b.CompanyId,
                    b.BranchId
                })
                .OnDelete(DeleteBehavior.Restrict);

            // BranchProduct - Product
            builder.Entity<BranchProduct>()
                .HasOne(bp => bp.Product)
                .WithMany(p => p.BranchProducts)
                .HasForeignKey(bp => new
                {
                    bp.CompanyId,
                    bp.ProductId
                })
                .HasPrincipalKey(p => new
                {
                    p.CompanyId,
                    p.ProductId
                })
                .OnDelete(DeleteBehavior.Restrict);

            // Prevent duplicate product assignments
            builder.Entity<BranchProduct>()
                .HasIndex(bp => new
                {
                    bp.CompanyId,
                    bp.BranchId,
                    bp.ProductId
                })
                .IsUnique();

        }
    }
}