using DiscographIQ.Application.Abstractions.Queries.Artists.BrowseArtists;
using DiscographIQ.Application.Abstractions.Repositories;
using DiscographIQ.Domain.Artists;
using FluentValidation;

namespace DiscographIQ.Application.Artists.Queries.BrowseArtists;

public sealed class BrowseArtistsQueryHandler(
    IArtistRepository artistRepository,
    IValidator<BrowseArtistsQuery> validator)
{
    public async Task<ArtistPage<Artist>> HandleAsync(BrowseArtistsQuery query, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(query, cancellationToken);
        var search = string.IsNullOrWhiteSpace(query.Search) ? null : query.Search;
        return await artistRepository.BrowseAsync(search, query.Page, query.PageSize, cancellationToken);
    }
}
