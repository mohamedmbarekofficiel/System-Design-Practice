using Microsoft.Extensions.DependencyInjection;

public static class CheckoutServiceCollectionExtensions
{
    public static IServiceCollection AddCheckoutServiceFactoryProvider(this IServiceCollection services)
    {
        services.AddScoped<ICheckoutServiceFactoryProvider, CheckoutServiceFactoryProvider>();

        services.AddScoped<ICheckoutServiceFactory, TNCheckoutServiceFactory>();
        services.AddScoped<ICheckoutServiceFactory, EUCheckoutServiceFactory>();

        services.AddSingleton(TimeProvider.System);
        
        return services;
    }
}