using Microsoft.EntityFrameworkCore;
using MyDietSheet.API.Data;
using MyDietSheet.API.Repositories;
using MyDietSheet.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

string? connectionString = builder.Configuration.GetConnectionString("DbConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "'ConnectionStrings:DbConnection' is not defined. " +
        "Set it via User Secrets (development) or environment variable (production).");
}

builder.Services.AddDbContext<MyDietSheetContext>
(
    options => options.UseNpgsql(connectionString)
);

// Repository add
builder.Services.AddScoped<UserRepository>();

// Service add
builder.Services.AddScoped<UserService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
