using inovasyapitest.Extensions;
using inovasyapitest.Models;
using inovasyapitest.Settings;
using Microsoft.EntityFrameworkCore;
using EntityFramework.Exceptions.PostgreSQL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi;
using inovasyapitest.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("*")   // your frontend origin(s)
              .AllowAnyHeader()
              .AllowAnyMethod();
        // .AllowCredentials(); // only if you send cookies/auth credentials
    });
});

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// Controllers (TokenController)
builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Paste your JWT token only (Swagger UI adds 'Bearer ')."
        };

        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });

        return Task.CompletedTask;
    });
});


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        ValidateAudience = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Key"] ?? string.Empty)),
        ValidateLifetime = false, // In any other application other then demo this needs to be true,
        ValidateIssuerSigningKey = true
    };
});

// Database (PostgreSQL)
var connectionString = builder.Configuration.GetConnectionString("AzzamPOSPostgreSQL")
    ?? throw new InvalidOperationException("Connection string 'AzzamPOSPostgreSQL' is missing.");

var azposApiConnectionString = builder.Configuration.GetConnectionString("AzzamPOSPostgreSQL");
builder.Services.AddDbContext<AzPosDBContext>(options =>
{
    options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    options.UseNpgsql(azposApiConnectionString);
    options.UseExceptionProcessor();
});

var azposAdminApiConnectionString = builder.Configuration.GetConnectionString("AzposAdminPostgreSQL");
builder.Services.AddDbContext<AzposAdminDBContext>(options =>
{
    options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    options.UseNpgsql(azposAdminApiConnectionString);
    options.UseExceptionProcessor();
});

// JWT settings, injected as IOptions<JwtSettings>
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

builder.Services.RegisterRepositories();

builder.Services.AddHttpContextAccessor();

builder.Services.AddMemoryCache();
builder.Services.AddScoped<SubscriptionFeatureService>();

var app = builder.Build();

// On by default; set EnableSwagger=false to hide the API docs.
var enableSwagger = app.Configuration.GetValue("EnableSwagger", true);

if (enableSwagger)
{
    app.MapOpenApi();   // serves /openapi/v1.json
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "inovasyapitest v1");
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () => Results.Ok(new { status = "ok" }));

app.Run();