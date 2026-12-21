using DiscographIQ.Application.Abstractions.Commands.Artists.CreateArtist;
using DiscographIQ.Application.Abstractions.Queries.Artists.BrowseArtists;
using DiscographIQ.Application.Abstractions.Queries.Artists.GetArtistById;
using DiscographIQ.Application.Abstractions.Repositories;
using DiscographIQ.Application.Artists.Commands.CreateArtist;
using DiscographIQ.Application.Artists.Queries.BrowseArtists;
using DiscographIQ.Application.Artists.Queries.GetArtistById;
using DiscographIQ.Domain.Artists;
using FluentValidation;
using FluentValidation.Results;
using Xunit;

namespace DiscographIQ.Application.Tests;

public sealed class ArtistApplicationTests
{
    private static readonly DateTimeOffset FixedUtcNow = new(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task CreateArtistCommandHandler_CreatesAndPersistsArtist()
    {
        var repository = new FakeArtistRepository();
        var handler = CreateHandler(repository);

        var artist = await handler.HandleAsync(
            new CreateArtistCommand("  Café  ", "band", "  ", 2026, null),
            CancellationToken.None);

        Assert.NotEqual(Guid.Empty, artist.Id);
        Assert.Equal("Café", artist.Name);
        Assert.Null(artist.CountryOfOrigin);
        Assert.Same(artist, Assert.Single(repository.Artists));
    }

    [Fact]
    public async Task CreateArtistCommandHandler_AllowsDuplicateNamesWithDistinctIds()
    {
        var repository = new FakeArtistRepository();
        var handler = CreateHandler(repository);
        var command = new CreateArtistCommand("Mesmo Nome", "soloArtist", null, null, null);

        var first = await handler.HandleAsync(command, CancellationToken.None);
        var second = await handler.HandleAsync(command, CancellationToken.None);

        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(2, repository.Artists.Count);
    }

    [Fact]
    public async Task CreateArtistCommandValidator_ReportsErrorsForInvalidFields()
    {
        var validator = new CreateArtistCommandValidator(new FixedTimeProvider(FixedUtcNow));
        var result = await validator.ValidateAsync(
            new CreateArtistCommand("  ", "0", new string('x', 101), 2027, new string('y', 2001)),
            TestContext.Current.CancellationToken);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == "Name");
        Assert.Contains(result.Errors, failure => failure.PropertyName == "Type");
        Assert.Contains(result.Errors, failure => failure.PropertyName == "CountryOfOrigin");
        Assert.Contains(result.Errors, failure => failure.PropertyName == "StartYear");
        Assert.Contains(result.Errors, failure => failure.PropertyName == "Description");
    }

    [Fact]
    public async Task CreateArtistCommandValidator_AcceptsCurrentUtcYear()
    {
        var validator = new CreateArtistCommandValidator(new FixedTimeProvider(FixedUtcNow));
        var result = await validator.ValidateAsync(
            new CreateArtistCommand("Nome", "band", null, 2026, null),
            TestContext.Current.CancellationToken);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task CreateArtistCommandHandler_PropagatesCancellationTokenToRepository()
    {
        var repository = new FakeArtistRepository();
        var handler = CreateHandler(repository);
        using var cancellation = new CancellationTokenSource();

        await handler.HandleAsync(new CreateArtistCommand("Nome", "band", null, null, null), cancellation.Token);

        Assert.Equal(cancellation.Token, repository.LastCancellationToken);
    }

    [Fact]
    public async Task CreateArtistCommandHandler_RejectsUnexpectedUnmappedTypeAfterValidation()
    {
        var handler = new CreateArtistCommandHandler(
            new FakeArtistRepository(),
            new AlwaysValidValidator<CreateArtistCommand>(),
            new FixedTimeProvider(FixedUtcNow));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.HandleAsync(new CreateArtistCommand("Nome", "invalid", null, null, null), CancellationToken.None));
    }

    [Fact]
    public async Task GetArtistByIdQueryHandler_ReturnsArtistOrNull()
    {
        var repository = new FakeArtistRepository();
        var existing = Artist.Create(Guid.NewGuid(), "Artista", ArtistType.Band, null, null, null, 2026);
        repository.Artists.Add(existing);
        var handler = new GetArtistByIdQueryHandler(repository);

        Assert.Same(existing, await handler.HandleAsync(new GetArtistByIdQuery(existing.Id), CancellationToken.None));
        Assert.Null(await handler.HandleAsync(new GetArtistByIdQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task BrowseArtistsQueryHandler_NormalizesBlankSearchAndReturnsPage()
    {
        var repository = new FakeArtistRepository();
        var handler = new BrowseArtistsQueryHandler(repository, new BrowseArtistsQueryValidator());

        var result = await handler.HandleAsync(new BrowseArtistsQuery("  ", 1, 20), CancellationToken.None);

        Assert.Null(repository.LastSearch);
        Assert.Equal(1, result.Page);
        Assert.Equal(20, result.PageSize);
        Assert.Equal(0, result.TotalPages);
    }

    [Fact]
    public async Task BrowseArtistsQueryHandler_PreservesNonBlankSearchText()
    {
        var repository = new FakeArtistRepository();
        var handler = new BrowseArtistsQueryHandler(repository, new BrowseArtistsQueryValidator());

        await handler.HandleAsync(new BrowseArtistsQuery(" Café ", 1, 20), CancellationToken.None);

        Assert.Equal(" Café ", repository.LastSearch);
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    [InlineData(int.MaxValue, 2)]
    public async Task BrowseArtistsQueryValidator_RejectsInvalidOrOverflowingPagination(int page, int pageSize)
    {
        var validator = new BrowseArtistsQueryValidator();

        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            validator.ValidateAndThrowAsync(new BrowseArtistsQuery(null, page, pageSize), TestContext.Current.CancellationToken));

        Assert.NotEmpty(exception.Errors);
    }

    [Fact]
    public async Task BrowseArtistsQueryHandler_PropagatesCancellationTokenToRepository()
    {
        var repository = new FakeArtistRepository();
        var handler = new BrowseArtistsQueryHandler(repository, new BrowseArtistsQueryValidator());
        using var cancellation = new CancellationTokenSource();

        await handler.HandleAsync(new BrowseArtistsQuery(null, 1, 20), cancellation.Token);

        Assert.Equal(cancellation.Token, repository.LastCancellationToken);
    }

    private static CreateArtistCommandHandler CreateHandler(FakeArtistRepository repository) => new(
        repository,
        new CreateArtistCommandValidator(new FixedTimeProvider(FixedUtcNow)),
        new FixedTimeProvider(FixedUtcNow));

    private sealed class FakeArtistRepository : IArtistRepository
    {
        public List<Artist> Artists { get; } = [];
        public string? LastSearch { get; private set; }
        public CancellationToken LastCancellationToken { get; private set; }

        public Task AddAsync(Artist artist, CancellationToken cancellationToken)
        {
            LastCancellationToken = cancellationToken;
            Artists.Add(artist);
            return Task.CompletedTask;
        }

        public Task<Artist?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            LastCancellationToken = cancellationToken;
            return Task.FromResult(Artists.SingleOrDefault(artist => artist.Id == id));
        }

        public Task<ArtistPage<Artist>> BrowseAsync(string? search, int page, int pageSize, CancellationToken cancellationToken)
        {
            LastSearch = search;
            LastCancellationToken = cancellationToken;
            return Task.FromResult(new ArtistPage<Artist>([], page, pageSize, 0, 0));
        }
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    private sealed class AlwaysValidValidator<T> : IValidator<T>
    {
        public ValidationResult Validate(T instance) => new();
        public Task<ValidationResult> ValidateAsync(T instance, CancellationToken cancellation = default) => Task.FromResult(new ValidationResult());
        public ValidationResult Validate(ValidationContext<T> context) => new();
        public Task<ValidationResult> ValidateAsync(ValidationContext<T> context, CancellationToken cancellation = default) => Task.FromResult(new ValidationResult());
        ValidationResult IValidator.Validate(IValidationContext context) => new();
        Task<ValidationResult> IValidator.ValidateAsync(IValidationContext context, CancellationToken cancellation) => Task.FromResult(new ValidationResult());
        public IValidatorDescriptor CreateDescriptor() => throw new NotSupportedException();
        public bool CanValidateInstancesOfType(Type type) => true;
    }
}
