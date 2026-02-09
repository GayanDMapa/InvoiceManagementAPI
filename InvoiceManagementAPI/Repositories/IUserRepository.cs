using InvoiceManagementAPI.Models;

namespace InvoiceManagementAPI.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(int id);
        Task<int> CreateAsync(User user);
        Task<bool> EmailExistsAsync(string email);
    }
}