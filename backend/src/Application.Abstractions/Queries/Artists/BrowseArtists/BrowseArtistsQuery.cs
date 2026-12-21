namespace DiscographIQ.Application.Abstractions.Queries.Artists.BrowseArtists;

public sealed record BrowseArtistsQuery(string? Search, int Page, int PageSize);
