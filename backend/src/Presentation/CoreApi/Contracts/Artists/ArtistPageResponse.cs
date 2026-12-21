using DiscographIQ.Application.Abstractions.Repositories;
using DiscographIQ.Domain.Artists;

namespace DiscographIQ.Api.Contracts.Artists;

public sealed record ArtistPageResponse(
    IReadOnlyList<ArtistResponse> Items,
    int Page,
    int PageSize,
    long TotalItems,
    long TotalPages)
{
    public static ArtistPageResponse FromDomain(ArtistPage<Artist> page) => new(
        page.Items.Select(ArtistResponse.FromDomain).ToArray(),
        page.Page,
        page.PageSize,
        page.TotalItems,
        page.TotalPages);
}
