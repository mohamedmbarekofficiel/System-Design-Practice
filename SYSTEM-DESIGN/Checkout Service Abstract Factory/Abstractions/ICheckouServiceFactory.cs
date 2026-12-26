public interface ICheckoutServiceFactory
{
    RegionCode Region { get; }
    ITaxCalculator CreateTaxCalculator();
    IShippingCalculator CreateShippingCalculator();
    IInvoiceGenerator CreateInvoiceGenerator(); 
    IReadOnlyCollection<IPaymentMethod> CreatePaymentMethod();
}