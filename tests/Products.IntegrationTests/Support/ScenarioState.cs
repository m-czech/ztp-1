using Refit;

namespace Products.IntegrationTests.Support;

/// <summary>Data shared between the step classes of a single scenario.</summary>
public sealed class ScenarioState
{
    public IApiResponse? LastResponse { get; set; }

    public Dictionary<string, int> ProductIds { get; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, int> PhraseIds { get; } = new(StringComparer.OrdinalIgnoreCase);

    public T LastContent<T>() =>
        LastResponse is IApiResponse<T> { IsSuccessStatusCode: true, Content: { } content }
            ? content
            : throw new InvalidOperationException(
                $"Expected a successful response with {typeof(T).Name}, got {(int?)LastResponse?.StatusCode}: {LastResponse?.Error?.Content}");

    public int ProductId(string name) =>
        ProductIds.TryGetValue(name, out var id) ? id : throw new KeyNotFoundException($"Product '{name}' was not created in this scenario.");

    public int PhraseId(string phrase) =>
        PhraseIds.TryGetValue(phrase, out var id) ? id : throw new KeyNotFoundException($"Phrase '{phrase}' was not created in this scenario.");
}
