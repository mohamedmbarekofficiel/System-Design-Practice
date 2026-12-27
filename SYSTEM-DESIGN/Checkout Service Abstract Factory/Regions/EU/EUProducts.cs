public class EUTaxCalculator : ITaxCalculator
{
    public Money CalculateTax(Order order)
    {
        // Implement EU tax calculation logic here
        decimal taxRate = 0.20m; // Example tax rate of 20%
        decimal taxAmount = order.Subtotal.Amount * taxRate;
        return new Money(taxAmount, order.Currency);
    }
}

public class EUShippingCalculator : IShippingCalculator
{
    public Money CalculateShipping(Order order)
    {
        // Implement EU shipping calculation logic here
        decimal shippingRate = 10.00m; // Example flat shipping rate for EU
        return new Money(shippingRate, order.Currency);
    }
}

public class EUInvoiceGenerator(IPdfRenderer rendrer, TimeProvider Clock) : IInvoiceGenerator
{
    public async Task<Invoice> GenerateInvoiceAsync(InvoiceRequest request, CancellationToken ct)
    {
        // Implement EU invoice generation logic here
        string invoiceNumber = $"EU-{Clock.GetUtcNow}-{Guid.NewGuid()}";
        string contentType = "application/pdf";
        byte[] content = await rendrer.RenderAsync(contentType, request, ct); // Assume this method generates a PDF invoice

        return new Invoice(invoiceNumber, request.Order.Currency, contentType, content);
    }
}

public class EUGiftCardPayment(IPaymentGateway paymentGateway) : IPaymentMethod
{
    PaymentMethodKind IPaymentMethod.Kind => PaymentMethodKind.GiftCard;

    async Task<PaymentResult> IPaymentMethod.ChargeClientAsync(Order order, Money amount, CancellationToken ct)
    {
        // Implement EU gift card payment processing logic here
        return await paymentGateway.ChargeClientAsync("eu-local-giftcard", amount, order.Id.ToString(), ct); // Assume this method interacts with a payment provider
    }
}

public class EUCardPayment(IPaymentGateway paymentGateway) : IPaymentMethod
{
    PaymentMethodKind IPaymentMethod.Kind => PaymentMethodKind.Card;

    async Task<PaymentResult> IPaymentMethod.ChargeClientAsync(Order order, Money amount, CancellationToken ct)
    {
        // Implement EU card payment processing logic here
        return await paymentGateway.ChargeClientAsync("eu-local-card", amount, order.Id.ToString(), ct); // Assume this method interacts with a payment provider 
    }
}

public class EUSepaTransferPayment(IPaymentGateway paymentGateway) : IPaymentMethod
{
    PaymentMethodKind IPaymentMethod.Kind => PaymentMethodKind.SEPATransfer;

    async Task<PaymentResult> IPaymentMethod.ChargeClientAsync(Order order, Money amount, CancellationToken ct)
    {
        // Implement EU SEPA transfer payment processing logic here
        return await paymentGateway.ChargeClientAsync("eu-local-sepa", amount, order.Id.ToString(), ct); // Assume this method interacts with a payment provider
    }
}

internal sealed class EUCheckoutServiceFactory(IPaymentGateway paymentGateway, IPdfRenderer renderer, TimeProvider Clock) : ICheckoutServiceFactory
{
    public RegionCode Region => new("EU");

    public ITaxCalculator CreateTaxCalculator()
    {
        return new EUTaxCalculator();
    }

    public IShippingCalculator CreateShippingCalculator()
    {
        return new EUShippingCalculator();
    }

    public IInvoiceGenerator CreateInvoiceGenerator()
    {
        return new EUInvoiceGenerator(renderer, Clock);
    }

    public IReadOnlyCollection<IPaymentMethod> CreatePaymentMethod()
    {
        return new List<IPaymentMethod>
        {
            new EUGiftCardPayment(paymentGateway),
            new EUCardPayment(paymentGateway),
            new EUSepaTransferPayment(paymentGateway)
        };
    }

}