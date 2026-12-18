namespace CrmApp;

public static class PricingServiceCollectionExtensions
{
    public static IServiceCollection AddPricing(this IServiceCollection services)
    {
        // The order matters because PriceCalculator uses the first rule that applies.
        services.AddSingleton<IPriceRule, StandardPriceRule>();
        services.AddSingleton<IPriceRule, EducationPriceRule>();
        services.AddSingleton<IPriceRule, PremiumPriceRule>();
        services.AddSingleton<IPriceRule, VipPriceRule>();
        services.AddSingleton<IPriceRule, PartnerPriceRule>();
        services.AddSingleton<PriceCalculator>();

        return services;
    }
}
