using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using Products.Business.Dtos;
using Products.Business.Options;
using Products.DataAccess.Entities;
using Products.DataAccess.Repositories;

namespace Products.Business.Validation;

public interface IProductValidator
{
    /// <summary>
    /// Validates a product against the domain rules.
    /// </summary>
    /// <param name="request">Data to validate.</param>
    /// <param name="productId">Id of the product being updated, or <c>null</c> when creating a new one.</param>
    /// <exception cref="Exceptions.ValidationException">Thrown when any rule is violated.</exception>
    Task ValidateAsync(ProductRequest request, int? productId, CancellationToken cancellationToken = default);
}

internal sealed partial class ProductValidator(
    IProductRepository products,
    IForbiddenPhraseRepository forbiddenPhrases,
    IOptions<PriceLimitsOptions> priceLimits) : IProductValidator
{
    public const int NameMinLength = 3;
    public const int NameMaxLength = 20;
    public const int PriceDecimalPlaces = 2;

    private const string NameField = "name";
    private const string CategoryField = "category";
    private const string PriceField = "price";
    private const string QuantityField = "quantity";

    public async Task ValidateAsync(ProductRequest request, int? productId, CancellationToken cancellationToken = default)
    {
        var errors = new ValidationErrors();

        await ValidateNameAsync(request.Name, productId, errors, cancellationToken);
        ValidateCategoryAndPrice(request.Category, request.Price, errors);
        ValidateQuantity(request.Quantity, errors);

        errors.ThrowIfAny();
    }

    private async Task ValidateNameAsync(string? name, int? productId, ValidationErrors errors, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            errors.Add(NameField, "Name is required.");
            return;
        }

        if (name.Length is < NameMinLength or > NameMaxLength)
        {
            errors.Add(NameField, $"Name must be between {NameMinLength} and {NameMaxLength} characters long.");
        }

        if (!LettersAndDigitsOnly().IsMatch(name))
        {
            errors.Add(NameField, "Name may contain only letters and digits.");
        }

        var forbidden = await FindForbiddenPhraseAsync(name, cancellationToken);
        if (forbidden is not null)
        {
            errors.Add(NameField, $"Name contains the forbidden phrase '{forbidden}'.");
        }

        if (!errors.HasErrorsFor(NameField) && await products.NameExistsAsync(name, productId, cancellationToken))
        {
            errors.Add(NameField, $"A product named '{name}' already exists.");
        }
    }

    private async Task<string?> FindForbiddenPhraseAsync(string name, CancellationToken cancellationToken)
    {
        var phrases = await forbiddenPhrases.GetAllAsync(cancellationToken);
        return phrases
            .Select(p => p.Phrase)
            .FirstOrDefault(phrase => name.Contains(phrase, StringComparison.OrdinalIgnoreCase));
    }

    private void ValidateCategoryAndPrice(string? categoryName, decimal? price, ValidationErrors errors)
    {
        var categoryIsValid = ProductCategoryParser.TryParse(categoryName, out var category);
        if (!categoryIsValid)
        {
            errors.Add(CategoryField, $"Category must be one of: {string.Join(", ", Enum.GetNames<ProductCategory>())}.");
        }

        if (price is null)
        {
            errors.Add(PriceField, "Price is required.");
            return;
        }

        if (decimal.Round(price.Value, PriceDecimalPlaces) != price.Value)
        {
            errors.Add(PriceField, $"Price can have at most {PriceDecimalPlaces} decimal places.");
        }

        if (categoryIsValid
            && priceLimits.Value.Categories.TryGetValue(category, out var range)
            && !range.Contains(price.Value))
        {
            errors.Add(PriceField, $"Price for category {category} must be between {range.Min} and {range.Max} PLN.");
        }
    }

    private static void ValidateQuantity(int? quantity, ValidationErrors errors)
    {
        if (quantity is null)
        {
            errors.Add(QuantityField, "Quantity is required.");
        }
        else if (quantity < 0)
        {
            errors.Add(QuantityField, "Quantity cannot be negative.");
        }
    }

    [GeneratedRegex(@"^[\p{L}\p{N}]+$")]
    private static partial Regex LettersAndDigitsOnly();
}
