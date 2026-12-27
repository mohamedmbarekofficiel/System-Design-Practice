public interface IPaymentMethod
{
    PaymentMethodKind Kind { get; }
    Task<PaymentResult> ChargeClientAsync(Order order, Money amount, CancellationToken ct);
}