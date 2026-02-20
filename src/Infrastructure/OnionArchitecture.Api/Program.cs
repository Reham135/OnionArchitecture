using Microsoft.EntityFrameworkCore;
using OnionArchitecture.Api.Middleware;
using OnionArchitecture.Application.Interfaces;
using OnionArchitecture.Application.Services;
using OnionArchitecture.Persistence.Context;
using OnionArchitecture.Persistence.Repositories;

namespace OnionArchitecture.Api;

/// <summary>
/// Program.cs - Composition Root
///
/// ONION ARCHITECTURE - DEPENDENCY INJECTION
/// ══════════════════════════════════════════
///
/// This is where we wire up all the layers:
///
///     ┌─────────────────────────────────────────────┐
///     │           INFRASTRUCTURE (Outer)            │
///     │  ┌───────────────────────────────────────┐  │
///     │  │         APPLICATION (Middle)          │  │
///     │  │  ┌─────────────────────────────────┐  │  │
///     │  │  │       DOMAIN (Inner Core)       │  │  │
///     │  │  │   Entities, Value Objects       │  │  │
///     │  │  └─────────────────────────────────┘  │  │
///     │  │   Interfaces, DTOs, Services          │  │
///     │  └───────────────────────────────────────┘  │
///     │   Controllers, Repositories, DbContext      │
///     └─────────────────────────────────────────────┘
///
/// Dependencies always point INWARD (toward the center).
/// </summary>
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // ════════════════════════════════════════════════════════════
        // DATABASE CONFIGURATION
        // ════════════════════════════════════════════════════════════
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        // ════════════════════════════════════════════════════════════
        // DEPENDENCY INJECTION - WIRING THE ONION LAYERS
        // ════════════════════════════════════════════════════════════

        // Repository implementations (Infrastructure implements Application interfaces)
        builder.Services.AddScoped<IProductRepository, ProductRepository>();
        builder.Services.AddScoped<IOrderRepository, OrderRepository>();

        // Application Services
        builder.Services.AddScoped<IProductService, ProductService>();
        builder.Services.AddScoped<IOrderService, OrderService>();

        // ════════════════════════════════════════════════════════════
        // ASP.NET CORE CONFIGURATION
        // ════════════════════════════════════════════════════════════
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new()
            {
                Title = "Onion Architecture Demo API",
                Version = "v1",
                Description = @"
A demo API showcasing Onion Architecture.

## Layer Structure (from center outward):
1. **Domain** (Core): Entities, Value Objects
2. **Application** (Core): Interfaces, DTOs, Services
3. **Infrastructure** (Outer): Persistence, API

## Key Difference from Hexagonal:
- ALL interfaces are in Application layer (not split between Domain and Application)
- No 'Ports and Adapters' terminology - just 'Interfaces' and 'Implementations'
- Layered structure rather than port-based
"
            });
        });

        var app = builder.Build();

        // Ensure database is created
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
        }

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseExceptionHandling();
        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
