using DiscographIQ.Application.Abstractions.Queries.Artists.GetArtistById;
using DiscographIQ.Application.Abstractions.Repositories;
using DiscographIQ.Domain.Artists;

namespace DiscographIQ.Application.Artists.Queries.GetArtistById;

public sealed class GetArtistByIdQueryHandler(IArtistRepository artistRepository)
{
    public Task<Artist?> HandleAsync(GetArtistByIdQuery query, CancellationToken cancellationToken) =>
        artistRepository.GetByIdAsync(query.ArtistId, cancellationToken);
}
