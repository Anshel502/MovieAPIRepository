using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MovieStoreApi.DTOs;
using MovieStoreApi.Models;
using MovieStoreApi.Repositories;
using MovieStoreApi.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Base de datos con Entity Framework Core (SQL Server)
builder.Services.AddDbContext<MovieStoreDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// 2. Repositorios (Scoped)
builder.Services.AddScoped<IRepository<Genre>, GenreRepository>();
builder.Services.AddScoped<IRepository<Director>, DirectorRepository>();
builder.Services.AddScoped<IRepository<Movie>, MovieRepository>();
builder.Services.AddScoped<IRepository<Customer>, CustomerRepository>();
builder.Services.AddScoped<IRepository<Sale>, SaleRepository>();

// 3. Servicios (Scoped, Keyed Scoped, Transient, Singleton)
builder.Services.AddScoped<ICrudService<GenreDto, GenreInsertDto, GenreUpdateDto>, GenreService>();
builder.Services.AddScoped<ICrudService<DirectorDto, DirectorInsertDto, DirectorUpdateDto>, DirectorService>();
builder.Services.AddScoped<ICrudService<MovieDto, MovieInsertDto, MovieUpdateDto>, MovieService>();
builder.Services.AddScoped<ICrudService<CustomerDto, CustomerInsertDto, CustomerUpdateDto>, CustomerService>();
builder.Services.AddScoped<ICrudService<SaleDto, SaleInsertDto, SaleUpdateDto>, SaleService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddKeyedScoped<IPricingService, RegularPricingService>("regular");
builder.Services.AddKeyedScoped<IPricingService, VipPricingService>("vip");

builder.Services.AddTransient<IReceiptCodeGenerator, ReceiptCodeGenerator>();
builder.Services.AddSingleton<IStoreAuditService, StoreAuditService>();

// 4. Validación con FluentValidation (Transient)
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// 5. Consumo de API externa con HttpClient y BaseAddress desde appsettings.json
builder.Services.AddHttpClient<IExternalMovieService, ExternalMovieService>(client =>
{
    var baseUrl = builder.Configuration["ExternalApis:MoviesBaseUrl"]
        ?? throw new InvalidOperationException("ExternalApis:MoviesBaseUrl no está configurado en appsettings.json.");
    client.BaseAddress = new Uri(baseUrl);
});

// 6. Autenticación JWT desde appsettings.json
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"] ?? throw new InvalidOperationException("Jwt:Key no está configurado en appsettings.json.");
var jwtIssuer = jwtSection["Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer no está configurado en appsettings.json.");
var jwtAudience = jwtSection["Audience"] ?? throw new InvalidOperationException("Jwt:Audience no está configurado en appsettings.json.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// 7. CORS con orígenes permitidos desde appsettings.json
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("MovieStoreCorsPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 8. Controladores y OpenAPI
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("MovieStoreCorsPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
