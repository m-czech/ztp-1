using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Products.Business.Options;
using Products.Business.Services;
using Products.Business.Validation;
using Products.DataAccess.Entities;

namespace Products.Business;

public static class DependencyInjection
{
    public static IServiceCollection AddBusiness(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<PriceLimitsOptions>()
            .Bind(configuration.GetSection(PriceLimitsOptions.SectionName))
            .Validate(
                options => Enum.GetValues<ProductCategory>().All(options.Categories.ContainsKey),
                "Price limits must be configured for every product category.")
            .ValidateOnStart();

        services.AddScoped<IProductValidator, ProductValidator>();
        services.AddScoped<IForbiddenPhraseValidator, ForbiddenPhraseValidator>();

        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IForbiddenPhraseService, ForbiddenPhraseService>();

        return services;
    }
}
