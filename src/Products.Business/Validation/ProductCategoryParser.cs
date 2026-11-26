using Products.DataAccess.Entities;

namespace Products.Business.Validation;

internal static class ProductCategoryParser
{
    public static bool TryParse(string? value, out ProductCategory category)
    {
        var name = Enum.GetNames<ProductCategory>()
            .FirstOrDefault(n => n.Equals(value?.Trim(), StringComparison.OrdinalIgnoreCase));

        category = name is null ? default : Enum.Parse<ProductCategory>(name);
        return name is not null;
    }
}
