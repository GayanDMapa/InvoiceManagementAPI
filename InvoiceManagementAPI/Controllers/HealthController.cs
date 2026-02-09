using Microsoft.AspNetCore.Mvc;

namespace InvoiceManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                status = "Healthy",
                timestamp = DateTime.UtcNow,
                message = "Invoice Management API is running!"
            });
        }

        [HttpGet("version")]
        public IActionResult GetVersion()
        {
            return Ok(new
            {
                version = "1.0.0",
                apiName = "Invoice Management API",
                framework = ".NET 8.0"
            });
        }
    }
}