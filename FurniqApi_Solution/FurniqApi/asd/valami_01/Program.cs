using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using valami_01.Modells;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("FurniqDb")
    ?? throw new InvalidOperationException("Missing connection string 'FurniqDb' in appsettings.json");

// The dump says MariaDB 10.4.32 (XAMPP). Change this if your server version is different.
builder.Services.AddDbContext<FurniqContext>(options =>
    options.UseMySql(connectionString, new MariaDbServerVersion(new Version(10, 4, 32))));

// The frontend (React / Vue / plain HTML...) runs on another port, so CORS must be open.
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy => policy
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseCors("Frontend");
app.MapControllers();

app.Run();
