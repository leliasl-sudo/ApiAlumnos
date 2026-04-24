using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// conexión MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
);

// OpenAPI (Scalar)
builder.Services.AddOpenApi();

var app = builder.Build();


    app.MapOpenApi();
    app.MapScalarApiReference(); // 🔥 SCALAR


app.UseAuthorization();

app.MapControllers();

app.Run();
