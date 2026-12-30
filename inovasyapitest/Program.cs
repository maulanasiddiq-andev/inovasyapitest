using inovasyapitest.Extensions;
using inovasyapitest.Models;
using inovasyapitest.Settings;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers (TokenController)
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Database (PostgreSQL)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");

builder.Services.AddDbContext<AzPosDBContext>(options => options.UseNpgsql(connectionString));

// JWT settings, injected as IOptions<JwtSettings>
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

builder.Services.RegisterRepositories();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();   // serves /openapi/v1.json
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "inovasyapitest v1");
    });
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();