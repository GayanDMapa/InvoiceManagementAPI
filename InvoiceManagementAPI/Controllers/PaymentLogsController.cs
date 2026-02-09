using Dapper;
using InvoiceManagementAPI.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentLogsController : ControllerBase
    {
        private readonly DbContext _dbContext;

        public PaymentLogsController(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

     
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var query = "SELECT * FROM PaymentLogs ORDER BY LoggedAt DESC";
            using var connection = _dbContext.CreateConnection();
            var logs = await connection.QueryAsync(query);
            return Ok(logs);
        }
        
        [HttpGet("invoice/{invoiceId}")]
        public async Task<IActionResult> GetByInvoiceId(int invoiceId)
        {
            var query = "SELECT * FROM PaymentLogs WHERE InvoiceId = @InvoiceId ORDER BY LoggedAt DESC";
            using var connection = _dbContext.CreateConnection();
            var logs = await connection.QueryAsync(query, new { InvoiceId = invoiceId });
            return Ok(logs);
        }
    }
}