using System.ComponentModel.DataAnnotations;

namespace InvoiceManagementAPI.DTOs;

public class UpdateInvoiceDto
{
    public string? CustomerName { get; set; }
        
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal? Amount { get; set; }
        
    public string? Status { get; set; }
}