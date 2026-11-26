using Products.DataAccess.Entities;

namespace Products.Business.Options;

public sealed record PriceRange(decimal Min, decimal Max)
{
    public bool Contains(decimal price) => price >= Min && price <= Max;
}

public sealed class PriceLimitsOptions
{
    public const string SectionName = "PriceLimits";

    public Dictionary<ProductCategory, PriceRange> Categories { get; init; } = [];
}
