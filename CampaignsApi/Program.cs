using System;
using System.Text;
using CampaignsApi.Data;
using CampaignsApi.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Configuration defaults
builder.Configuration.AddEnvironmentVariables();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddEndpointsApiExplorer();

// Database: allow switching provider via configuration
// Configuration values:
//   "Database": { "Provider": "Sqlite" }  // or "SqlServer"
// Connection string taken from ConnectionStrings:DefaultConnection
var dbProvider = builder.Configuration["Database:Provider"] ?? "Sqlite";
var defaultConnection = builder.Configuration.GetConnectionString(builder.Configuration["Database:Provider"]!);

if (dbProvider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
{
    // Default SQL Server connection if none provided
    var sqlServerConn = defaultConnection ?? "Server=localhost;Database=CampaignsDb;Trusted_Connection=True;TrustServerCertificate=True;";
    builder.Services.AddDbContext<AppDbContext>(options => 
        options.UseSqlServer(sqlServerConn)
    );
}
else
{
    // Fallback to SQLite
    var sqliteConn = defaultConnection ?? "Data Source=campaigns.db";
    builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(sqliteConn));
}

// Validators
builder.Services.AddValidatorsFromAssemblyContaining<CreateCampaignDtoValidator>();

// Authentication (JWT symmetric key - replace with proper issuer/keys for prod)
var jwtKey = builder.Configuration["Jwt:Key"] ?? "replace-this-with-a-secure-key-please";
var key = Encoding.ASCII.GetBytes(jwtKey);
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });

// Swagger with JWT support
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Campaigns API",
        Version = "v1",
        Description = "API for managing marketing campaigns",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "API Support",
            Email = "support@example.com"
        }
    });
    
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// CORS and health checks
builder.Services.AddCors();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    
    // Redirect root to Swagger UI
    // app.MapGet("/", () => Results.Redirect("/swagger"));
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors(policy => policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapControllers();

app.Run();

// Expose Program for WebApplicationFactory in tests
public partial class Program { }
