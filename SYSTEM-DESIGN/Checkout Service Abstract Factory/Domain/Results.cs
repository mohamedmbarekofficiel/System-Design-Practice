public record PaymentResult(bool Succeeded, string? TransactionId = null, string? FailureReason = null, string failureReason = null);
public record Invoice(string Number, string Currency, string ContentType, byte[] Content);
public record InvoiceRequest(Order Order, Money Subtotal, Money Tax, Money Shipping, Money Total, string TransactionId);
public record CheckoutResult(Money Subtotal, Money Tax, Money Shipping, Money Total, string TransactionId, Invoice Invoice);