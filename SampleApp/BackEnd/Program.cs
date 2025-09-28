using Microsoft.AspNetCore.OpenApi;
using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add controllers for API endpoints
builder.Services.AddControllers();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    // current workaround for port forwarding in codespaces
    // https://github.com/dotnet/aspnetcore/issues/57332
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Servers = [];
        return Task.CompletedTask;
    });
});

// Register AppDbContext with PostgreSQL
builder.Services.AddDbContext<BackEnd.Models.AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

// Map controller routes (e.g., /api/Users)
app.MapControllers();

// ...existing code for battery management endpoints...


// Quick connectivity test endpoint for Supabase/PostgreSQL
app.MapGet("/dbtest", async (BackEnd.Models.AppDbContext db) =>
{
    try
    {
        var userCount = await db.Users.CountAsync();
        return Results.Ok($"Database connectivity OK. User count: {userCount}");
    }
    catch (Exception ex)
    {
        return Results.Problem($"Database connectivity failed: {ex.Message}");
    }
});

app.Run();
