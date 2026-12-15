
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using WarehouseApi.Data;
using WarehouseApi.DTOs;
using WarehouseApi.Repositories;
using WarehouseApi.Services;
using WarehouseApi.Settings;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Конфигурация
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt"));

// EF Core и SQLite
builder.Services.AddDbContext<WarehouseContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("WarehouseDatabase")));

// DI: разные времена жизни сервисов
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);
builder.Services.AddTransient<RequestMarker>();

// JWT Authentication
var jwtSettings = builder.Configuration
    .GetSection("Jwt")
    .Get<JwtSettings>()!;

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key не найден.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("WarehouseStaff", policy =>
        policy.RequireRole("Менеджер", "Кладовщик"));

    options.AddPolicy("ManagerOnly", policy =>
        policy.RequireRole("Менеджер"));
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("WarehouseCors", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Warehouse API",
        Version = "v1",
        Description = "REST API управления складом"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Введите JWT-токен"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Обработка ошибок
builder.Services.AddProblemDetails();

var app = builder.Build();

// Middleware pipeline
app.UseExceptionHandler();
app.UseCors("WarehouseCors");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

// Проверка работы сервера и DI
app.MapGet("/api/info", (
    TimeProvider clock,
    RequestMarker marker) =>
{
    return Results.Ok(new
    {
        Application = "Warehouse API",
        Time = clock.GetUtcNow(),
        RequestId = marker.Id
    });
});

// Авторизация
app.MapPost("/api/auth/login", (
    LoginDto dto,
    AuthService authService) =>
{
    var token = authService.Login(dto);

    if (token == null)
        return Results.Unauthorized();

    return Results.Ok(new
    {
        AccessToken = token,
        TokenType = "Bearer"
    });
})
.AllowAnonymous()
.WithTags("Authentication");

// Группа товаров
var products = app.MapGroup("/api/products")
    .WithTags("Products")
    .RequireAuthorization("WarehouseStaff");

// Получение всех товаров

products.MapGet("/", async (
    ProductService service,
    [FromQuery] string? search,
    [FromQuery] string? sortBy,
    [FromQuery] bool descending = false,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 100) =>
{
    var result = await service.GetAllAsync(
        search, sortBy, descending, page, pageSize);

    return Results.Ok(result);
});



// Получение товара по ID
products.MapGet("/{id:int}", async (
    int id,
    ProductService service) =>
{
    var product = await service.GetByIdAsync(id);

    return product == null
        ? Results.NotFound()
        : Results.Ok(product);
});

// Добавление товара
products.MapPost("/", async (
    CreateProductDto dto,
    ProductService service,
    WarehouseContext db) =>
{
    var validationResults = new List<ValidationResult>();

    bool valid = Validator.TryValidateObject(
        dto,
        new ValidationContext(dto),
        validationResults,
        true);

    if (!valid)
    {
        var errors = validationResults
            .SelectMany(r => r.MemberNames.Select(name => new
            {
                Name = name,
                Error = r.ErrorMessage ?? "Некорректное значение"
            }))
            .GroupBy(x => x.Name)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.Error).ToArray());

        return Results.ValidationProblem(errors);
    }

    bool supplierExists = await db.Suppliers
        .AnyAsync(s => s.Id == dto.SupplierId);

    if (!supplierExists)
        return Results.BadRequest(new
        {
            Error = "Поставщик не найден."
        });

    var created = await service.CreateAsync(dto);

    return Results.Created(
        $"/api/products/{created!.Id}",
        created);
});

// Изменение товара
products.MapPut("/{id:int}", async (
    int id,
    UpdateProductDto dto,
    ProductService service) =>
{
    var validationResults = new List<ValidationResult>();

    bool valid = Validator.TryValidateObject(
        dto,
        new ValidationContext(dto),
        validationResults,
        true);

    if (!valid)
    {
        var errors = validationResults
            .SelectMany(r => r.MemberNames.Select(name => new
            {
                Name = name,
                Error = r.ErrorMessage ?? "Некорректное значение"
            }))
            .GroupBy(x => x.Name)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.Error).ToArray());

        return Results.ValidationProblem(errors);
    }

    bool updated = await service.UpdateAsync(id, dto);

    return updated
        ? Results.NoContent()
        : Results.NotFound();
});

// Удаление товара — только менеджер
products.MapDelete("/{id:int}", async (
    int id,
    ProductService service) =>
{
    bool deleted = await service.DeleteAsync(id);

    return deleted
        ? Results.NoContent()
        : Results.NotFound();
})
.RequireAuthorization("ManagerOnly");

app.Run();

public partial class Program { }

public class RequestMarker
{
    public Guid Id { get; } = Guid.NewGuid();
}
