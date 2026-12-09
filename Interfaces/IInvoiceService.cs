
using POSInvoiceSystem.Models;

namespace POSInvoiceSystem.Interfaces
{
    public interface IInvoiceService
    {
        Task<List<Invoice>> GetAllAsync();
        Task<Invoice?> GetByIdAsync(int id);
    }
}
