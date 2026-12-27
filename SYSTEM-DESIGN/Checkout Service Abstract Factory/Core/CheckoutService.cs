public class CheckoutService(ICheckoutServiceFactoryProvider factoryProvider)
{
    public async Task<CheckoutResult> CheckoutAsync(Order order, RegionCode regionCode, PaymentMethodKind paymentMethodKind, CancellationToken ct)
    {
        var factory = factoryProvider.GetFactory(regionCode);
        var paymentService = factory.CreatePaymentMethod().FirstOrDefault(x => x.Kind == paymentMethodKind) ?? throw new UnsupportedPaymentMethodException(regionCode, paymentMethodKind);
        var invoiceService = factory.CreateInvoiceGenerator();
        var taxService = factory.CreateTaxCalculator();
        var shippingService = factory.CreateShippingCalculator();

        var tax = taxService.CalculateTax(order);
        var shipping = shippingService.CalculateShipping(order);

        var totalAmount = order.Subtotal + tax + shipping;

        var paymentResult = await paymentService.ChargeClientAsync(order, totalAmount, ct);

        if (!paymentResult.Succeeded)
        {
            throw new PaymentDeclinedException(paymentResult.FailureReason);
        }


        var invoiceRequest = new InvoiceRequest(order, order.Subtotal, tax, shipping, totalAmount, paymentResult.TransactionId);
        var invoice = await invoiceService.GenerateInvoiceAsync(invoiceRequest, ct);

        return new CheckoutResult(order.Subtotal, tax, shipping, totalAmount, paymentResult.TransactionId, invoice);
    }
    
}