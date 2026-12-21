using DiscographIQ.Domain.Artists;

namespace DiscographIQ.Application.Abstractions.Repositories;

public sealed record ArtistPage<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    long TotalItems,
    long TotalPages);

public interface IArtistRepository
{
    Task AddAsync(Artist artist, CancellationToken cancellationToken);
    Task<Artist?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<ArtistPage<Artist>> BrowseAsync(string? search, int page, int pageSize, CancellationToken cancellationToken);
}
