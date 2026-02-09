using Dapper;
using InvoiceManagementAPI.Data;

namespace InvoiceManagementAPI.Repositories
{
    public class PaymentLogRepository : IPaymentLogRepository
    {
        private readonly DbContext _dbContext;

        public PaymentLogRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> LogPaymentAsync(int invoiceId, string message)
        {
            var query = @"INSERT INTO PaymentLogs (InvoiceId, Message, LoggedAt) 
                         VALUES (@InvoiceId, @Message, @LoggedAt);
                         SELECT CAST(SCOPE_IDENTITY() as int)";

            using var connection = _dbContext.CreateConnection();
            return await connection.QuerySingleAsync<int>(query, new
            {
                InvoiceId = invoiceId,
                Message = message,
                LoggedAt = DateTime.UtcNow
            });
        }
    }
}