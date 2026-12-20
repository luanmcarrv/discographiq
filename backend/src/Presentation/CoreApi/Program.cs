using DiscographIQ.Api.Errors;
using DiscographIQ.Application.Abstractions.Commands.Artists.CreateArtist;
using DiscographIQ.Application.Abstractions.Queries.Artists.BrowseArtists;
using DiscographIQ.Application.Abstractions.Repositories;
using DiscographIQ.Application.Artists.Commands.CreateArtist;
using DiscographIQ.Application.Artists.Queries.BrowseArtists;
using DiscographIQ.Application.Artists.Queries.GetArtistById;
using DiscographIQ.Domain.Artists;
using DiscographIQ.Infrastructure.Persistence;
using DiscographIQ.Infrastructure.Persistence.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5000");

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddSingleton(TimeProvider.System);

var connectionString = builder.Configuration.GetConnectionString("DiscographIQ")
    ?? throw new InvalidOperationException("A connection string 'DiscographIQ' deve ser configurada localmente.");
builder.Services.AddDbContext<DiscographIQDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddScoped<IArtistRepository, EfArtistRepository>();
builder.Services.AddScoped<IValidator<CreateArtistCommand>, CreateArtistCommandValidator>();
builder.Services.AddScoped<IValidator<BrowseArtistsQuery>, BrowseArtistsQueryValidator>();
builder.Services.AddScoped<CreateArtistCommandHandler>();
builder.Services.AddScoped<GetArtistByIdQueryHandler>();
builder.Services.AddScoped<BrowseArtistsQueryHandler>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health");
app.MapControllers();

app.MapGet("/api/info", () => Results.Ok(new
{
    Name = "DiscographIQ API",
    Version = "0.1.0",
    Status = "Running",
    Description = "Music catalog and technical analysis platform"
}))
.WithName("GetApiInfo");

app.Run();

public partial class Program { }
