
var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Health check
app.MapHealthChecks("/health");

// API endpoints
app.MapGet("/api/info", () => Results.Ok(new
{
    Name = "DiscographIQ API",
    Version = "0.1.0",
    Status = "Running",
    Description = "Music catalog and technical analysis platform"
}))
.WithName("GetApiInfo");

app.Run();
