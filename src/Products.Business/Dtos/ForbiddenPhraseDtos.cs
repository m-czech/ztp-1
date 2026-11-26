namespace Products.Business.Dtos;

public sealed record ForbiddenPhraseRequest(string? Phrase);

public sealed record ForbiddenPhraseDto(int Id, string Phrase);
