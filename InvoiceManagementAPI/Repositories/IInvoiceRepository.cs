using InvoiceManagementAPI.Models;

namespace InvoiceManagementAPI.Repositories
{
    public interface IInvoiceRepository
    {
        Task<IEnumerable<Invoice>> GetAllAsync();
        Task<Invoice?> GetByIdAsync(int id);
        Task<int> CreateAsync(Invoice invoice);
        Task<bool> UpdateAsync(Invoice invoice);
        Task<bool> DeleteAsync(int id);
        Task<bool> InvoiceNumberExistsAsync(string invoiceNumber);
    }
}