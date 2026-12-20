namespace DiscographIQ.Application.Abstractions.Commands.Artists.CreateArtist;

public sealed record CreateArtistCommand(
    string? Name,
    string? Type,
    string? CountryOfOrigin,
    int? StartYear,
    string? Description);
