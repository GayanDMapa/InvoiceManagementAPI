using System.ComponentModel.DataAnnotations;

namespace InvoiceManagementAPI.DTOs;

public class CreateInvoiceDto
{
    [Required]
    public string InvoiceNumber { get; set; } = string.Empty;

    [Required]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }

    public string Status { get; set; } = "Draft";
}