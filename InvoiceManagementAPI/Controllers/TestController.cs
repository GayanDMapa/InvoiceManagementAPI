using Microsoft.AspNetCore.Mvc;
using InvoiceManagementAPI.Data;
using Dapper;

namespace InvoiceManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly DbContext _dbContext;

        public TestController(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("connection")]
        public async Task<IActionResult> TestConnection()
        {
            try
            {
                using var connection = _dbContext.CreateConnection();
                var result = await connection.QueryFirstOrDefaultAsync<int>("SELECT 1");
                
                return Ok(new { 
                    success = true, 
                    message = "Database connection successful!",
                    result = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { 
                    success = false, 
                    message = "Database connection failed!", 
                    error = ex.Message 
                });
            }
        }
    }
}