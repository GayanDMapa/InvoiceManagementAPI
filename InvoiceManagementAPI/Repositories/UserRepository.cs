using Dapper;
using InvoiceManagementAPI.Data;
using InvoiceManagementAPI.Models;

namespace InvoiceManagementAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DbContext _dbContext;

        public UserRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            var query = "SELECT * FROM Users WHERE Email = @Email";
            using var connection = _dbContext.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<User>(query, new { Email = email });
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            var query = "SELECT * FROM Users WHERE Id = @Id";
            using var connection = _dbContext.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<User>(query, new { Id = id });
        }

        public async Task<int> CreateAsync(User user)
        {
            var query = @"INSERT INTO Users (Name, Email, Password, Role, CreatedAt) 
                         VALUES (@Name, @Email, @Password, @Role, @CreatedAt);
                         SELECT CAST(SCOPE_IDENTITY() as int)";
            
            using var connection = _dbContext.CreateConnection();
            return await connection.QuerySingleAsync<int>(query, user);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            var query = "SELECT COUNT(1) FROM Users WHERE Email = @Email";
            using var connection = _dbContext.CreateConnection();
            var count = await connection.ExecuteScalarAsync<int>(query, new { Email = email });
            return count > 0;
        }
    }
}