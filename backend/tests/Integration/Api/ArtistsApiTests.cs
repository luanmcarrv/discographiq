using System.Net;
using System.Net.Http.Json;
using System.IO;
using System.Text.Json;
using DiscographIQ.Api.Errors;
using DiscographIQ.Api.Contracts.Artists;
using DiscographIQ.Domain.Artists;
using DiscographIQ.Infrastructure.Persistence;
using DiscographIQ.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Testcontainers.PostgreSql;
using Xunit;

namespace DiscographIQ.Api.IntegrationTests;

public sealed class ArtistsApiTests : IAsyncLifetime
{
    private readonly DateTimeOffset _fixedUtcNow = new(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);
    private PostgreSqlContainer _postgres = null!;
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    public async ValueTask InitializeAsync()
    {
        _postgres = new PostgreSqlBuilder("postgres:18.7-bookworm")
            .WithDatabase("discographiq_tests")
            .WithUsername("discographiq")
            .WithPassword("test-only-password")
            .Build();
        await _postgres.StartAsync(TestContext.Current.CancellationToken);

        _factory = CreateFactory(_postgres.GetConnectionString());
        await ApplyMigrationsAsync(_factory);
        _client = _factory.CreateClient();
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    [Fact]
    public async Task Create_GetAndValidation_FollowApprovedHttpContracts()
    {
        await ResetDatabaseAsync();
        using var created = await PostAsJsonAsync("/api/artists", new
        {
            name = "  João & Banda  ",
            type = "band",
            countryOfOrigin = " \t ",
            startYear = 2000,
            description = "   "
        });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);
        var artist = await created.Content.ReadFromJsonAsync<ArtistResponse>(cancellationToken: TestContext.Current.CancellationToken);
        Assert.NotNull(artist);
        Assert.NotEqual(Guid.Empty, artist.Id);
        Assert.Equal("João & Banda", artist.Name);
        Assert.Equal("band", artist.Type);
        Assert.Null(artist.CountryOfOrigin);
        Assert.Null(artist.Description);

        using var get = await GetAsync($"/api/artists/{artist.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var fetched = await get.Content.ReadFromJsonAsync<ArtistResponse>(cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal(artist, fetched);

        using var malformedId = await GetAsync("/api/artists/not-a-guid");
        Assert.Equal(HttpStatusCode.BadRequest, malformedId.StatusCode);
        Assert.Equal("application/problem+json", malformedId.Content.Headers.ContentType?.MediaType);

        using var missingId = await GetAsync($"/api/artists/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, missingId.StatusCode);
        using var missingJson = JsonDocument.Parse(await missingId.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Contains("Não existe registro correspondente", missingJson.RootElement.GetProperty("detail").GetString());

        using var badName = await PostAsJsonAsync("/api/artists", new { name = "  ", type = "band" });
        Assert.Equal(HttpStatusCode.BadRequest, badName.StatusCode);
        using var badNameJson = JsonDocument.Parse(await badName.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.True(badNameJson.RootElement.GetProperty("errors").TryGetProperty("name", out _));

        using var numericType = await PostAsJsonAsync("/api/artists", new { name = "Artista", type = 0 });
        Assert.Equal(HttpStatusCode.BadRequest, numericType.StatusCode);

        using var invalidType = await PostAsJsonAsync("/api/artists", new { name = "Artista", type = "Band" });
        Assert.Equal(HttpStatusCode.BadRequest, invalidType.StatusCode);
        using var missingType = await PostAsJsonAsync("/api/artists", new { name = "Artista" });
        Assert.Equal(HttpStatusCode.BadRequest, missingType.StatusCode);

        using var futureYear = await PostAsJsonAsync("/api/artists", new { name = "Artista", type = "soloArtist", startYear = 2027 });
        Assert.Equal(HttpStatusCode.BadRequest, futureYear.StatusCode);
        using var futureYearJson = JsonDocument.Parse(await futureYear.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.True(futureYearJson.RootElement.GetProperty("errors").TryGetProperty("startYear", out _));

        using var invalidPage = await GetAsync("/api/artists?page=one&pageSize=20");
        Assert.Equal(HttpStatusCode.BadRequest, invalidPage.StatusCode);
        using var overflowPage = await GetAsync("/api/artists?page=2147483647&pageSize=100");
        Assert.Equal(HttpStatusCode.BadRequest, overflowPage.StatusCode);

        var countBefore = await GetTotalCountAsync();
        using var reads = await GetAsync("/api/artists?page=1&pageSize=20");
        Assert.Equal(HttpStatusCode.OK, reads.StatusCode);
        Assert.Equal(countBefore, await GetTotalCountAsync());
    }

    [Fact]
    public async Task MigrationsAndDesignTimeFactoryCanBuildAndReverseTheModel()
    {
        await ResetDatabaseAsync();
        var factory = new DiscographIQDbContextFactory();
        await using var context = factory.CreateDbContext([]);
        var migrations = context.GetService<IMigrationsAssembly>();

        Assert.NotNull(migrations.ModelSnapshot?.Model);
        Assert.Equal("20261219200553_InitialArtistCatalog", migrations.ModelSnapshot?.LastMigrationId);
        var migration = Assert.Single(migrations.Migrations);
        Assert.NotNull(migrations.CreateMigration(migration.Value, context.Database.ProviderName!).TargetModel);

        var repository = new EfArtistRepository(context);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            repository.BrowseAsync(null, int.MaxValue, 100, TestContext.Current.CancellationToken));

        await context.Database.MigrateAsync("0", TestContext.Current.CancellationToken);
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        Assert.True(await context.Database.CanConnectAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ExceptionHandlerMapsDomainRulesAndPreservesRequestCancellation()
    {
        var handler = new ApiExceptionHandler(
            _factory.Services.GetRequiredService<ILogger<ApiExceptionHandler>>(),
            _factory.Services.GetRequiredService<IProblemDetailsService>());
        var httpContext = new DefaultHttpContext { RequestServices = _factory.Services };
        await using var responseBody = new MemoryStream();
        httpContext.Response.Body = responseBody;

        var handled = await handler.TryHandleAsync(
            httpContext,
            new ArtistRuleViolationException("startYear", "Ano inválido."),
            TestContext.Current.CancellationToken);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status400BadRequest, httpContext.Response.StatusCode);
        responseBody.Position = 0;
        using var problem = await JsonDocument.ParseAsync(responseBody, cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(problem.RootElement.GetProperty("errors").TryGetProperty("startYear", out _));

        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        httpContext.RequestAborted = cancellation.Token;
        var handledCancellation = await handler.TryHandleAsync(
            httpContext,
            new OperationCanceledException(),
            cancellation.Token);
        Assert.False(handledCancellation);
    }

    [Fact]
    public async Task Search_IsCaseAndAccentInsensitive_AndTreatsPatternCharactersLiterally()
    {
        await ResetDatabaseAsync();
        var accented = await CreateArtistAsync("Café 100%_Rock", "band");
        var plain = await CreateArtistAsync("Cafe Acoustic", "band");
        await CreateArtistAsync("Café 100X_Rock", "soloArtist");

        using var accentSearch = await GetAsync("/api/artists?search=CAFE&page=1&pageSize=20");
        Assert.Equal(HttpStatusCode.OK, accentSearch.StatusCode);
        var accentPage = await accentSearch.Content.ReadFromJsonAsync<ArtistPageResponse>(cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal(3, accentPage!.TotalItems);
        Assert.Contains(accentPage.Items, item => item.Id == accented.Id);
        Assert.Contains(accentPage.Items, item => item.Id == plain.Id);
        Assert.Equal("Café 100%_Rock", accentPage.Items.Single(item => item.Id == accented.Id).Name);

        var pagedSearchIds = new List<Guid>();
        for (var page = 1; page <= 3; page++)
        {
            using var response = await GetAsync($"/api/artists?search=CAFE&page={page}&pageSize=1");
            var result = await response.Content.ReadFromJsonAsync<ArtistPageResponse>(cancellationToken: TestContext.Current.CancellationToken);
            Assert.Equal(3, result!.TotalItems);
            pagedSearchIds.AddRange(result.Items.Select(item => item.Id));
        }
        Assert.Equal(3, pagedSearchIds.Distinct().Count());

        var literalQuery = Uri.EscapeDataString("%_");
        using var literalSearch = await GetAsync($"/api/artists?search={literalQuery}&page=1&pageSize=20");
        var literalPage = await literalSearch.Content.ReadFromJsonAsync<ArtistPageResponse>(cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal(1, literalPage!.TotalItems);
        Assert.Equal(accented.Id, Assert.Single(literalPage.Items).Id);

        using var blankSearch = await GetAsync("/api/artists?search=%20%20&page=1&pageSize=20");
        var blankPage = await blankSearch.Content.ReadFromJsonAsync<ArtistPageResponse>(cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal(3, blankPage!.TotalItems);
    }

    [Fact]
    public async Task Browse_UsesDefaultsAndReturnsStableCultureOrderedPages()
    {
        await ResetDatabaseAsync();
        using var emptyResponse = await GetAsync("/api/artists");
        Assert.Equal(HttpStatusCode.OK, emptyResponse.StatusCode);
        var emptyResult = await emptyResponse.Content.ReadFromJsonAsync<ArtistPageResponse>(cancellationToken: TestContext.Current.CancellationToken);
        Assert.Empty(emptyResult!.Items);

        using var healthResponse = await GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, healthResponse.StatusCode);
        using var infoResponse = await GetAsync("/api/info");
        Assert.Equal(HttpStatusCode.OK, infoResponse.StatusCode);

        await CreateArtistAsync("Zebra", "band");
        await CreateArtistAsync("Banana", "band");
        await CreateArtistAsync("Açaí", "soloArtist");
        await CreateArtistAsync("Café", "band");
        await CreateArtistAsync("Café", "soloArtist");

        using var defaultsResponse = await GetAsync("/api/artists");
        Assert.Equal(HttpStatusCode.OK, defaultsResponse.StatusCode);
        var defaults = await defaultsResponse.Content.ReadFromJsonAsync<ArtistPageResponse>(cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal(1, defaults!.Page);
        Assert.Equal(20, defaults.PageSize);
        Assert.Equal(5, defaults.TotalItems);
        Assert.Equal(1, defaults.TotalPages);

        var allItems = new List<ArtistResponse>();
        for (var page = 1; page <= defaults.TotalItems; page++)
        {
            using var response = await GetAsync($"/api/artists?page={page}&pageSize=1");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = await response.Content.ReadFromJsonAsync<ArtistPageResponse>(cancellationToken: TestContext.Current.CancellationToken);
            Assert.Equal(5, result!.TotalItems);
            allItems.AddRange(result.Items);
        }

        Assert.Equal(new[] { "Açaí", "Banana", "Café", "Café", "Zebra" }, allItems.Select(item => item.Name));
        var equalNames = allItems.Where(item => item.Name == "Café").Select(item => item.Id.ToString("D")).ToArray();
        Assert.Equal(equalNames.Order(StringComparer.Ordinal), equalNames);

        using var maximumPageSize = await GetAsync("/api/artists?pageSize=100");
        Assert.Equal(HttpStatusCode.OK, maximumPageSize.StatusCode);
        var maximumPage = await maximumPageSize.Content.ReadFromJsonAsync<ArtistPageResponse>(cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal(5, maximumPage!.Items.Count);

        using var beyondLast = await GetAsync("/api/artists?page=99&pageSize=1");
        Assert.Equal(HttpStatusCode.OK, beyondLast.StatusCode);
        var emptyPage = await beyondLast.Content.ReadFromJsonAsync<ArtistPageResponse>(cancellationToken: TestContext.Current.CancellationToken);
        Assert.Empty(emptyPage!.Items);
        Assert.Equal(5, emptyPage.TotalItems);

        using var tooLargePageSize = await GetAsync("/api/artists?pageSize=101");
        Assert.Equal(HttpStatusCode.BadRequest, tooLargePageSize.StatusCode);
    }

    [Fact]
    public async Task DataSurvivesRecreatingApplicationAgainstSameDatabase()
    {
        await ResetDatabaseAsync();
        var artist = await CreateArtistAsync("Persistente", "soloArtist");
        _client.Dispose();
        await _factory.DisposeAsync();

        _factory = CreateFactory(_postgres.GetConnectionString());
        await ApplyMigrationsAsync(_factory);
        _client = _factory.CreateClient();

        using var response = await GetAsync($"/api/artists/{artist.Id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var persisted = await response.Content.ReadFromJsonAsync<ArtistResponse>(cancellationToken: TestContext.Current.CancellationToken);
        Assert.NotNull(persisted);
        Assert.Equal(artist, persisted);
    }

    [Fact]
    public async Task UnexpectedPersistenceFailureReturnsGenericProblemDetails()
    {
        await using var unavailableFactory = CreateFactory("Host=127.0.0.1;Port=1;Database=missing;Username=missing;Timeout=1");
        using var client = unavailableFactory.CreateClient();

        using var response = await client.PostAsJsonAsync(
            "/api/artists",
            new { name = "Artista", type = "band" },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Equal("Ocorreu uma falha interna.", json.RootElement.GetProperty("title").GetString());
        Assert.False(json.RootElement.TryGetProperty("exception", out _));
    }

    private Task<HttpResponseMessage> GetAsync(string uri) => _client.GetAsync(uri, TestContext.Current.CancellationToken);

    private Task<HttpResponseMessage> PostAsJsonAsync<T>(string uri, T value) =>
        _client.PostAsJsonAsync(uri, value, TestContext.Current.CancellationToken);

    private WebApplicationFactory<Program> CreateFactory(string connectionString)
    {
        // Minimal hosting reads the connection string while Program executes, before
        // WebApplicationFactory's ConfigureAppConfiguration callback is applied.
        Environment.SetEnvironmentVariable("ConnectionStrings__DiscographIQ", connectionString);

        return new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DiscographIQ"] = connectionString
                }));
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<TimeProvider>();
                services.AddSingleton<TimeProvider>(new FixedTimeProvider(_fixedUtcNow));
            });
        });
    }

    private static async Task ApplyMigrationsAsync(WebApplicationFactory<Program> factory)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<DiscographIQDbContext>();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
    }

    private async Task ResetDatabaseAsync()
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<DiscographIQDbContext>();
        await context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE artists", TestContext.Current.CancellationToken);
    }

    private async Task<ArtistResponse> CreateArtistAsync(string name, string type)
    {
        using var response = await PostAsJsonAsync("/api/artists", new { name, type });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ArtistResponse>(cancellationToken: TestContext.Current.CancellationToken))!;
    }

    private async Task<long> GetTotalCountAsync()
    {
        using var response = await GetAsync("/api/artists?page=1&pageSize=20");
        var page = await response.Content.ReadFromJsonAsync<ArtistPageResponse>(cancellationToken: TestContext.Current.CancellationToken);
        return page!.TotalItems;
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
