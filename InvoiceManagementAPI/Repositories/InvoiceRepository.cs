using Dapper;
using InvoiceManagementAPI.Data;
using InvoiceManagementAPI.Models;

namespace InvoiceManagementAPI.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly DbContext _dbContext;

        public InvoiceRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Invoice>> GetAllAsync()
        {
            var query = "SELECT * FROM Invoices ORDER BY CreatedDate DESC";
            using var connection = _dbContext.CreateConnection();
            return await connection.QueryAsync<Invoice>(query);
        }

        public async Task<Invoice?> GetByIdAsync(int id)
        {
            var query = "SELECT * FROM Invoices WHERE InvoiceId = @Id";
            using var connection = _dbContext.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Invoice>(query, new { Id = id });
        }

        public async Task<int> CreateAsync(Invoice invoice)
        {
            var query = @"INSERT INTO Invoices (InvoiceNumber, CustomerName, Amount, Status, CreatedDate) 
                         VALUES (@InvoiceNumber, @CustomerName, @Amount, @Status, @CreatedDate);
                         SELECT CAST(SCOPE_IDENTITY() as int)";
            
            using var connection = _dbContext.CreateConnection();
            return await connection.QuerySingleAsync<int>(query, invoice);
        }

        public async Task<bool> UpdateAsync(Invoice invoice)
        {
            var query = @"UPDATE Invoices 
                         SET CustomerName = @CustomerName, 
                             Amount = @Amount, 
                             Status = @Status 
                         WHERE InvoiceId = @InvoiceId";
            
            using var connection = _dbContext.CreateConnection();
            var affectedRows = await connection.ExecuteAsync(query, invoice);
            return affectedRows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var query = "DELETE FROM Invoices WHERE InvoiceId = @Id";
            using var connection = _dbContext.CreateConnection();
            var affectedRows = await connection.ExecuteAsync(query, new { Id = id });
            return affectedRows > 0;
        }

        public async Task<bool> InvoiceNumberExistsAsync(string invoiceNumber)
        {
            var query = "SELECT COUNT(1) FROM Invoices WHERE InvoiceNumber = @InvoiceNumber";
            using var connection = _dbContext.CreateConnection();
            var count = await connection.ExecuteScalarAsync<int>(query, new { InvoiceNumber = invoiceNumber });
            return count > 0;
        }
    }
}