using DiscographIQ.Domain.Artists;

namespace DiscographIQ.Api.Contracts.Artists;

public sealed record ArtistResponse(
    Guid Id,
    string Name,
    string Type,
    string? CountryOfOrigin,
    int? StartYear,
    string? Description)
{
    public static ArtistResponse FromDomain(Artist artist) => new(
        artist.Id,
        artist.Name,
        ArtistTypeNames.ToWireValue(artist.Type),
        artist.CountryOfOrigin,
        artist.StartYear,
        artist.Description);
}
