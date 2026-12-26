public interface IInvoiceGenerator
{
    Task<Invoice> GenerateInvoiceAsync(InvoiceRequest request, CancellationToken ct);
}