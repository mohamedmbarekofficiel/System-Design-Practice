public class CheckoutServiceFactoryProvider : ICheckoutServiceFactoryProvider
{
    private readonly Dictionary<RegionCode, ICheckoutServiceFactory> _factories;

    public CheckoutServiceFactoryProvider(IEnumerable<ICheckoutServiceFactory> factories)
    {
        _factories = factories.ToDictionary(factory => factory.Region);
    }

    public ICheckoutServiceFactory GetFactory(RegionCode regionCode)
    {
        return _factories.TryGetValue(regionCode, out var factory) ? factory : throw new UnsupportedRegionException(regionCode);
    }
}