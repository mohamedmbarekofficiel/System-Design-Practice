public class CheckoutService(ICheckoutServiceFactoryProvider factoryProvider)
{
    public Task<CheckoutResult> CheckoutAsync(Order order, RegionCode regionCode, PaymentMethodKind paymentMethodKind, CancellationToken ct)
    {
        var factory = factoryProvider.GetFactory(regionCode);
        var paymentService = factory.CreatePaymentMethod();
        var invoiceService = factory.CreateInvoiceGenerator();
        var taxService = factory.CreateTaxCalculator();
        var shippingService = factory.CreateShippingCalculator();

        var tax = taxService.CalculateTax(order);
        var shipping = shippingService.CalculateShipping(order);

        var paymentResult = paymentService.FirstOrDefault(x => x.Kind == paymentMethodKind)?.ProcessPaymentAsync(order, order.Subtotal, ct).Result;

        if (!paymentResult.Succeeded)
        {
            throw new PaymentDeclinedException(paymentResult.FailureReason);
        }


        var invoiceRequest = new InvoiceRequest(order, order.Subtotal, tax, shipping, order.Subtotal, paymentResult.TransactionId);
        var invoice = invoiceService.GenerateInvoiceAsync(invoiceRequest, ct);

        return Task.FromResult(new CheckoutResult(order.Subtotal, tax, shipping, order.Subtotal, paymentResult.TransactionId, invoice.Result));
    }
    
}