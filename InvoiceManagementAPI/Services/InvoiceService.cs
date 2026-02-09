using InvoiceManagementAPI.DTOs;
using InvoiceManagementAPI.Models;
using InvoiceManagementAPI.Repositories;

namespace InvoiceManagementAPI.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IPaymentLogRepository _paymentLogRepository;
        private readonly IBackgroundTaskQueue _backgroundTaskQueue;
        private readonly ILogger<InvoiceService> _logger;

        public InvoiceService(
            IInvoiceRepository invoiceRepository,
            IPaymentLogRepository paymentLogRepository,
            IBackgroundTaskQueue backgroundTaskQueue,
            ILogger<InvoiceService> logger)
        {
            _invoiceRepository = invoiceRepository;
            _paymentLogRepository = paymentLogRepository;
            _backgroundTaskQueue = backgroundTaskQueue;
            _logger = logger;
        }

        public async Task<IEnumerable<Invoice>> GetAllInvoicesAsync()
        {
            return await _invoiceRepository.GetAllAsync();
        }

        public async Task<Invoice?> GetInvoiceByIdAsync(int id)
        {
            return await _invoiceRepository.GetByIdAsync(id);
        }

        public async Task<Invoice?> CreateInvoiceAsync(CreateInvoiceDto createDto)
        {
            if (await _invoiceRepository.InvoiceNumberExistsAsync(createDto.InvoiceNumber))
            {
                return null;
            }

            var invoice = new Invoice
            {
                InvoiceNumber = createDto.InvoiceNumber,
                CustomerName = createDto.CustomerName,
                Amount = createDto.Amount,
                Status = createDto.Status,
                CreatedDate = DateTime.UtcNow
            };

            invoice.InvoiceId = await _invoiceRepository.CreateAsync(invoice);

            return invoice;
        }

        public async Task<Invoice?> UpdateInvoiceAsync(int id, UpdateInvoiceDto updateDto)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(id);
            if (invoice == null)
            {
                return null;
            }

            // Store old status to detect changes
            var oldStatus = invoice.Status;

            // Update invoice fields
            if (!string.IsNullOrEmpty(updateDto.CustomerName))
                invoice.CustomerName = updateDto.CustomerName;

            if (updateDto.Amount.HasValue)
                invoice.Amount = updateDto.Amount.Value;

            if (!string.IsNullOrEmpty(updateDto.Status))
                invoice.Status = updateDto.Status;

            var success = await _invoiceRepository.UpdateAsync(invoice);

            if (!success)
            {
                return null;
            }

            // ========== ASYNC PROCESSING: Trigger background task if status changed to "Paid" ==========
            if (oldStatus != "Paid" && invoice.Status == "Paid")
            {
                _logger.LogInformation(
                    "Invoice {InvoiceNumber} (ID: {InvoiceId}) status changed to Paid. Queuing background task...",
                    invoice.InvoiceNumber, invoice.InvoiceId);

                // Queue the background task
                _backgroundTaskQueue.QueueBackgroundWorkItem(async token =>
                {
                    await LogPaymentConfirmationAsync(invoice.InvoiceId, invoice.InvoiceNumber, invoice.Amount);
                });
            }

            return invoice;
        }

        public async Task<bool> DeleteInvoiceAsync(int id)
        {
            return await _invoiceRepository.DeleteAsync(id);
        }

        /// <summary>
        /// Background task: Log payment confirmation
        /// </summary>
        private async Task LogPaymentConfirmationAsync(int invoiceId, string invoiceNumber, decimal amount)
        {
            try
            {
                // Simulate processing delay (e.g., calling payment gateway, sending email, etc.)
                await Task.Delay(2000);

                var message = $"Payment confirmed for Invoice {invoiceNumber}. Amount: ${amount:N2}. Processed at {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC";

                // Log to database
                await _paymentLogRepository.LogPaymentAsync(invoiceId, message);

                // Log to console
                _logger.LogInformation(
                    "[PAYMENT CONFIRMATION] Invoice {InvoiceNumber} (ID: {InvoiceId}) has been marked as PAID. Amount: ${Amount:N2}",
                    invoiceNumber, invoiceId, amount);

                Console.WriteLine($"\n✅ {message}\n");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, 
                    "Failed to log payment confirmation for Invoice {InvoiceNumber} (ID: {InvoiceId})",
                    invoiceNumber, invoiceId);
            }
        }
    }
}