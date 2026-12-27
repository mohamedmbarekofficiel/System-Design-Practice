public interface IPaymentGateway
{
    Task<PaymentResult> ChargeClientAsync(string gatewayId, Money amount, string orderReference, CancellationToken ct);
}

public interface IPdfRenderer
{
    Task<byte[]> RenderAsync(string template, object model, CancellationToken ct);
}