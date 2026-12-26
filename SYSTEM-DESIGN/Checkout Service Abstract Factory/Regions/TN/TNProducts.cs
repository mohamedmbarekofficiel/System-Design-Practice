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

public class TNInvoiceGenerator : IInvoiceGenerator
{
    public async Task<Invoice> GenerateInvoiceAsync(InvoiceRequest request, CancellationToken ct)
    {
        // TN invoice generation logic
        string invoiceNumber = $"TN-{Guid.NewGuid()}";
        string contentType = "application/pdf";
        byte[] content = await GeneratePdfInvoiceAsync(request, ct); // Assume this method generates a PDF invoice

        return new Invoice(invoiceNumber, request.Order.Currency, contentType, content);
    }

    private Task<byte[]> GeneratePdfInvoiceAsync(InvoiceRequest request, CancellationToken ct)
    {
        // Placeholder for PDF generation logic
        return Task.FromResult(new byte[0]); // Return an empty byte array for simplicity
    }
}


public class TNCardPayment : IPaymentMethod
{   
    PaymentMethodKind IPaymentMethod.Kind => PaymentMethodKind.Card;

    Task<PaymentResult> IPaymentMethod.ProcessPaymentAsync(Order order, Money amount, CancellationToken ct)
    {
        // TN card payment processing logic
        bool paymentSucceeded = ProcessCardPayment(order, amount); // Assume this method interacts with a payment provider

        if (paymentSucceeded)
        {
            string transactionId = Guid.NewGuid().ToString(); // Simulate a transaction ID
            return Task.FromResult(new PaymentResult(true, transactionId));
        }
        else
        {
            return Task.FromResult(new PaymentResult(false, failureReason: "Card payment failed"));
        }
    }

    private bool ProcessCardPayment(Order order, Money amount)
    {
        // Placeholder for card payment processing logic
        return true; // Simulate a successful payment for simplicity
    }
}

public class TNCashPayment : IPaymentMethod
{
    PaymentMethodKind IPaymentMethod.Kind => PaymentMethodKind.CashOnDelivery;

    Task<PaymentResult> IPaymentMethod.ProcessPaymentAsync(Order order, Money amount, CancellationToken ct)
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
            return Task.FromResult(new PaymentResult(false, failureReason: "Cash payment failed"));
        }
    }

    private bool ProcessCashPayment(Order order, Money amount)
    {
        // Placeholder for cash payment processing logic
        return true; // Simulate a successful payment for simplicity
    }
}


public class TNCheckoutServiceFactory : ICheckoutServiceFactory
{
    public RegionCode Region => RegionCode.TN;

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
        return new TNInvoiceGenerator();
    }

    public IReadOnlyCollection<IPaymentMethod> CreatePaymentMethod()
    {
        return new List<IPaymentMethod>
        {
            new TNCardPayment(),
            new TNCashPayment()
        };
    }
}