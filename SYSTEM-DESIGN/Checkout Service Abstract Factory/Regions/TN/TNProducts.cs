using System.Formats.Asn1;

public class TNTaxCalculator : ITaxCalculator
{
    public Money CalculateTax(Order order)
    {
        // TN tax calculation logic
        decimal taxRate = 0.07m; // Example tax rate for TN
        decimal taxAmount = order.Subtotal.Amount * taxRate;
        return new Money(taxAmount, order.Currency);
    }
}

public class TNShippingCalculator : IShippingCalculator
{
    public Money CalculateShipping(Order order)
    {
        // TN shipping calculation logic
        decimal shippingRate = 5.00m; // Example flat shipping rate for TN
        return new Money(shippingRate, order.Currency);
    }
}

public class TNInvoiceGenerator(IPdfRenderer renderer, TimeProvider Clock) : IInvoiceGenerator
{
    public async Task<Invoice> GenerateInvoiceAsync(InvoiceRequest request, CancellationToken ct)
    {
        // TN invoice generation logic
        string invoiceNumber = $"TN-{Clock.GetUtcNow}-{Guid.NewGuid()}";
        string contentType = "application/pdf";
        byte[] content = await renderer.RenderAsync(contentType, request, ct); // Assume this method generates a PDF invoice

        return new Invoice(invoiceNumber, request.Order.Currency, contentType, content);
    }
}


public class TNCardPayment(IPaymentGateway paymentGateway) : IPaymentMethod
{
    PaymentMethodKind IPaymentMethod.Kind => PaymentMethodKind.Card;

    async Task<PaymentResult> IPaymentMethod.ChargeClientAsync(Order order, Money amount, CancellationToken ct)
    {
        // TN card payment processing logic
        return await paymentGateway.ChargeClientAsync("tn-local-card", amount, order.Id.ToString(), ct); // Assume this method interacts with a payment provider

    }
}
public class TNCashPayment : IPaymentMethod
{
    PaymentMethodKind IPaymentMethod.Kind => PaymentMethodKind.CashOnDelivery;

    Task<PaymentResult> IPaymentMethod.ChargeClientAsync(Order order, Money amount, CancellationToken ct)
    {
        // TN cash payment processing logic
        bool paymentSucceeded = ProcessCashPayment(order, amount); // Assume this method interacts with a payment provider

        if (paymentSucceeded)
        {
            string transactionId = Guid.NewGuid().ToString(); // Simulate a transaction ID
            return Task.FromResult(new PaymentResult(true, transactionId));
        }
        else
        {
            return Task.FromResult(new PaymentResult(false, FailureReason: "Cash payment failed"));
        }
    }

    private bool ProcessCashPayment(Order order, Money amount)
    {
        // Placeholder for cash payment processing logic
        return true; // Simulate a successful payment for simplicity
    }
}


internal sealed class TNCheckoutServiceFactory(IPaymentGateway gateway, IPdfRenderer renderer, TimeProvider Clock) : ICheckoutServiceFactory
{
    public RegionCode Region => new("TN");

    public ITaxCalculator CreateTaxCalculator()
    {
        return new TNTaxCalculator();
    }

    public IShippingCalculator CreateShippingCalculator()
    {
        return new TNShippingCalculator();
    }

    public IInvoiceGenerator CreateInvoiceGenerator()
    {
        return new TNInvoiceGenerator(renderer, Clock);
    }

    public IReadOnlyCollection<IPaymentMethod> CreatePaymentMethod()
    {
        return new List<IPaymentMethod>
        {
            new TNCardPayment(gateway),
            new TNCashPayment()
        };
    }
}
