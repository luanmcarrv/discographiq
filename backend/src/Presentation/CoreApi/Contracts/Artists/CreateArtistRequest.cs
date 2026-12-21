namespace DiscographIQ.Api.Contracts.Artists;

public sealed record CreateArtistRequest(
    string? Name,
    string? Type,
    string? CountryOfOrigin,
    int? StartYear,
    string? Description);
