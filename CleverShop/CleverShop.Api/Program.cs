var builder = WebApplication.CreateBuilder(args);

// Swagger UI (recommended for the course)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Health checks
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapHealthChecks("/health");

app.MapGet("/hello", () => Results.Ok(new { message = "CleverShop API is running" }));

app.Run();
