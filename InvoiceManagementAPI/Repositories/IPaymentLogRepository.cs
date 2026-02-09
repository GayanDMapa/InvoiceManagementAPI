namespace InvoiceManagementAPI.Repositories
{
    public interface IPaymentLogRepository
    {
        Task<int> LogPaymentAsync(int invoiceId, string message);
    }
}