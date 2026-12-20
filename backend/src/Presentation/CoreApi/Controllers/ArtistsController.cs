using DiscographIQ.Api.Contracts.Artists;
using DiscographIQ.Application.Abstractions.Commands.Artists.CreateArtist;
using DiscographIQ.Application.Abstractions.Queries.Artists.BrowseArtists;
using DiscographIQ.Application.Abstractions.Queries.Artists.GetArtistById;
using DiscographIQ.Application.Artists.Commands.CreateArtist;
using DiscographIQ.Application.Artists.Queries.BrowseArtists;
using DiscographIQ.Application.Artists.Queries.GetArtistById;
using DiscographIQ.Domain.Artists;
using Microsoft.AspNetCore.Mvc;

namespace DiscographIQ.Api.Controllers;

[ApiController]
[Route("api/artists")]
public sealed class ArtistsController(
    CreateArtistCommandHandler createArtist,
    GetArtistByIdQueryHandler getArtistById,
    BrowseArtistsQueryHandler browseArtists) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ArtistResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ArtistResponse>> Create(
        [FromBody] CreateArtistRequest request,
        CancellationToken cancellationToken)
    {
        var artist = await createArtist.HandleAsync(
            new CreateArtistCommand(request.Name, request.Type, request.CountryOfOrigin, request.StartYear, request.Description),
            cancellationToken);
        var response = ArtistResponse.FromDomain(artist);
        return CreatedAtAction(nameof(GetById), new { artistId = artist.Id }, response);
    }

    [HttpGet("{artistId}")]
    [ProducesResponseType<ArtistResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ArtistResponse>> GetById(string artistId, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(artistId, out var id))
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Identificador inválido.");
        }

        var artist = await getArtistById.HandleAsync(new GetArtistByIdQuery(id), cancellationToken);
        if (artist is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Artista não encontrado.",
                detail: "Não existe registro correspondente.");
        }

        return Ok(ArtistResponse.FromDomain(artist));
    }

    [HttpGet]
    [ProducesResponseType<ArtistPageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ArtistPageResponse>> Browse(
        [FromQuery] string? search,
        [FromQuery] int page = ArtistRules.DefaultPage,
        [FromQuery] int pageSize = ArtistRules.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await browseArtists.HandleAsync(new BrowseArtistsQuery(search, page, pageSize), cancellationToken);
        return Ok(ArtistPageResponse.FromDomain(result));
    }
}
