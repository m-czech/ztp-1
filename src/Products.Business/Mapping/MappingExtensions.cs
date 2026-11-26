using Products.Business.Dtos;
using Products.Business.Validation;
using Products.DataAccess.Entities;

namespace Products.Business.Mapping;

internal static class MappingExtensions
{
    public static ProductSummaryDto ToSummaryDto(this Product product) =>
        new(product.Id, product.Name, product.Price);

    public static ProductDetailsDto ToDetailsDto(this Product product) =>
        new(product.Id, product.Name, product.Category.ToString(), product.Price, product.Quantity);

    public static ProductHistoryEntryDto ToDto(this ProductHistoryEntry entry) =>
        new(entry.Id, entry.ProductId, entry.ChangeType.ToString(), entry.PropertyName, entry.OldValue, entry.NewValue, entry.ChangedAt);

    public static ForbiddenPhraseDto ToDto(this ForbiddenPhrase phrase) =>
        new(phrase.Id, phrase.Phrase);

    /// <summary>Copies request values onto an entity. The request must already be validated.</summary>
    public static void ApplyTo(this ProductRequest request, Product product)
    {
        ProductCategoryParser.TryParse(request.Category, out var category);

        product.Name = request.Name!;
        product.Category = category;
        product.Price = request.Price!.Value;
        product.Quantity = request.Quantity!.Value;
    }
}
