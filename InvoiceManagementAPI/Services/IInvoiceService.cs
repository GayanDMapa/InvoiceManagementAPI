using InvoiceManagementAPI.DTOs;
using InvoiceManagementAPI.Models;

namespace InvoiceManagementAPI.Services
{
    public interface IInvoiceService
    {
        Task<IEnumerable<Invoice>> GetAllInvoicesAsync();
        Task<Invoice?> GetInvoiceByIdAsync(int id);
        Task<Invoice?> CreateInvoiceAsync(CreateInvoiceDto createDto);
        Task<Invoice?> UpdateInvoiceAsync(int id, UpdateInvoiceDto updateDto);
        Task<bool> DeleteInvoiceAsync(int id);
    }
}