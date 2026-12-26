public interface ICheckoutServiceFactoryProvider   
{
    ICheckoutServiceFactory GetFactory(RegionCode region);
}