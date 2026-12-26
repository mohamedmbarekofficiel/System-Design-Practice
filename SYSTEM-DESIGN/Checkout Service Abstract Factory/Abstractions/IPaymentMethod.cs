public interface IPaymentMethod
{
    PaymentMethodKind Kind { get; }
    Task<PaymentResult> ProcessPaymentAsync(Order order, Money amount, CancellationToken ct);
}