# Onion Architecture Demo

A .NET 8 Web API demonstrating **Onion Architecture** with Products and Orders domain.

## What is Onion Architecture?

Onion Architecture, introduced by Jeffrey Palermo in 2008, organizes code in **concentric layers** like an onion. The core principle is that dependencies always point **inward** toward the center.

```
┌─────────────────────────────────────────────────────────────────┐
│                     INFRASTRUCTURE (Outer)                       │
│                   Controllers, Repositories                      │
│  ┌───────────────────────────────────────────────────────────┐  │
│  │                  APPLICATION (Middle)                      │  │
│  │              Interfaces, DTOs, Services                    │  │
│  │  ┌─────────────────────────────────────────────────────┐  │  │
│  │  │                  DOMAIN (Core)                       │  │  │
│  │  │            Entities, Value Objects                   │  │  │
│  │  │              Business Rules                          │  │  │
│  │  └─────────────────────────────────────────────────────┘  │  │
│  └───────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘

                 Dependencies point INWARD → → →
```

## Key Principles

1. **The Domain is the center** - Business logic is at the core
2. **Dependencies point inward** - Outer layers depend on inner layers, never the reverse
3. **Inner layers define interfaces** - Outer layers implement them
4. **Infrastructure is external** - Databases, APIs, UI are implementation details

## Project Structure

```
src/
├── Core/                                    # Inner layers (THE CORE)
│   │
│   ├── OnionArchitecture.Domain/            # INNERMOST LAYER
│   │   ├── Entities/                        # Business objects
│   │   │   ├── Product.cs
│   │   │   └── Order.cs
│   │   ├── ValueObjects/
│   │   │   └── OrderStatus.cs
│   │   └── Exceptions/
│   │       └── DomainException.cs
│   │
│   └── OnionArchitecture.Application/       # MIDDLE LAYER
│       ├── Interfaces/                      # ALL interfaces live here
│       │   ├── IProductRepository.cs
│       │   ├── IOrderRepository.cs
│       │   ├── IProductService.cs
│       │   └── IOrderService.cs
│       ├── DTOs/
│       │   ├── ProductDTOs.cs
│       │   └── OrderDTOs.cs
│       └── Services/
│           ├── ProductService.cs
│           └── OrderService.cs
│
└── Infrastructure/                          # OUTER LAYER
    │
    ├── OnionArchitecture.Persistence/       # Database concerns
    │   ├── Context/
    │   │   └── AppDbContext.cs
    │   └── Repositories/
    │       ├── ProductRepository.cs
    │       └── OrderRepository.cs
    │
    └── OnionArchitecture.Api/               # HTTP/API concerns
        ├── Controllers/
        │   ├── ProductsController.cs
        │   └── OrdersController.cs
        ├── Middleware/
        │   └── ExceptionHandlingMiddleware.cs
        └── Program.cs                       # Composition Root
```

## Layer Details

### Layer 1: Domain (Innermost Core)

The **absolute center** of the onion. Contains pure business logic with **ZERO dependencies**.

```
OnionArchitecture.Domain/
├── Entities/           # Business objects with behavior
├── ValueObjects/       # Immutable value types
└── Exceptions/         # Domain-specific exceptions
```

**Example - Product Entity:**
```csharp
public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }

    // Business behavior encapsulated in the entity
    public void DecreaseStock(int quantity)
    {
        if (Stock < quantity)
            throw new InvalidOperationException("Insufficient stock");
        Stock -= quantity;
    }
}
```

**Key Point:** Domain knows nothing about databases, HTTP, or any external concern.

---

### Layer 2: Application (Middle Layer)

Wraps around Domain. Contains **ALL interfaces** and application logic.

```
OnionArchitecture.Application/
├── Interfaces/         # ALL interfaces (repos + services)
├── DTOs/               # Data transfer objects
└── Services/           # Use case implementations
```

**Example - All Interfaces in One Place:**
```csharp
// Repository interface (implemented by Infrastructure)
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
}

// Service interface (implemented in this layer)
public interface IProductService
{
    Task<ProductResponse> CreateProductAsync(CreateProductRequest request);
    Task<ProductResponse> GetProductAsync(Guid id);
}
```

**Key Point:** Application layer defines WHAT the system can do, not HOW it does it.

---

### Layer 3: Infrastructure (Outermost Layer)

The **outer ring** that implements all external concerns.

```
Infrastructure/
├── Persistence/        # Database implementation
│   ├── Context/        # EF Core DbContext
│   └── Repositories/   # Repository implementations
│
└── Api/                # HTTP API
    ├── Controllers/    # REST endpoints
    └── Program.cs      # DI configuration
```

**Example - Repository Implementation:**
```csharp
// Implements interface from Application layer
public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
    }
}
```

**Key Point:** Infrastructure implements interfaces defined in Application layer.

---

## Dependency Flow

```
┌──────────────────┐      ┌──────────────────┐      ┌──────────────────┐
│  Infrastructure  │ ───► │   Application    │ ───► │     Domain       │
│     (Outer)      │      │    (Middle)      │      │     (Core)       │
└──────────────────┘      └──────────────────┘      └──────────────────┘
        │                         │                         │
   Implements              Depends on                  No dependencies
   interfaces              Domain only                 (pure business)
```

**Dependency Rules:**
- Domain has **NO** dependencies
- Application depends **only** on Domain
- Infrastructure depends on Application (to implement interfaces)

---

## Comparison with Hexagonal Architecture

| Aspect | Onion Architecture | Hexagonal Architecture |
|--------|-------------------|----------------------|
| **Creator** | Jeffrey Palermo (2008) | Alistair Cockburn (2005) |
| **Metaphor** | Concentric circles (onion) | Hexagon with ports |
| **Repository Interfaces** | **Application** layer | **Domain** layer |
| **Service Interfaces** | Application layer | Application layer |
| **Terminology** | Layers, Core | Ports, Adapters |
| **Focus** | Layer hierarchy | Symmetry of I/O |

### Visual Comparison

```
ONION                                 HEXAGONAL
═════                                 ═════════

Core/Domain/                          Domain/
├── Entities/                         ├── Entities/
└── ValueObjects/                     ├── Ports/Driven/        ←── Interfaces HERE
                                      │   └── IProductRepository
Core/Application/                     └── ValueObjects/
├── Interfaces/        ←── ALL HERE
│   ├── IProductRepository            Application/
│   └── IProductService               ├── Ports/Driving/
├── DTOs/                             │   └── IProductService
└── Services/                         ├── Services/
                                      └── DTOs/
Infrastructure/
├── Persistence/                      Infrastructure/
│   └── Repositories/                 └── Adapters/Driven/
└── Api/                                  └── ProductRepository
    └── Controllers/
                                      WebApi/
                                      └── Adapters/Driving/
                                          └── ProductsController
```

---

## Running the Application

### Prerequisites
- .NET 8 SDK
- SQL Server LocalDB

### Steps

1. **Navigate to the API project**
   ```bash
   cd src/Infrastructure/OnionArchitecture.Api
   ```

2. **Run the application**
   ```bash
   dotnet run
   ```

3. **Open Swagger UI**
   ```
   https://localhost:<port>/swagger
   ```

---

## API Endpoints

### Products
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/products` | Get all products |
| GET | `/api/products/{id}` | Get product by ID |
| POST | `/api/products` | Create a product |
| PATCH | `/api/products/{id}/stock` | Update product stock |
| DELETE | `/api/products/{id}` | Delete a product |

### Orders
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/orders` | Get all orders |
| GET | `/api/orders/{id}` | Get order by ID |
| POST | `/api/orders` | Create an order |
| POST | `/api/orders/{id}/confirm` | Confirm an order |
| POST | `/api/orders/{id}/ship` | Ship an order |
| POST | `/api/orders/{id}/cancel` | Cancel an order |

---

## Example Usage

### Create a Product
```bash
curl -X POST https://localhost:55759/api/products \
  -H "Content-Type: application/json" \
  -d '{"name": "Laptop", "price": 999.99, "initialStock": 10}'
```

### Create an Order
```bash
curl -X POST https://localhost:55759/api/orders \
  -H "Content-Type: application/json" \
  -d '{"productId": "<product-guid>", "quantity": 2}'
```

### Order Lifecycle
```bash
# Confirm order
curl -X POST https://localhost:55759/api/orders/<id>/confirm

# Ship order
curl -X POST https://localhost:55759/api/orders/<id>/ship
```

---

## Benefits of Onion Architecture

| Benefit | Description |
|---------|-------------|
| **Testability** | Core layers can be tested without infrastructure |
| **Maintainability** | Clear separation makes code easier to maintain |
| **Flexibility** | Swap infrastructure without touching business logic |
| **Independence** | Business rules don't depend on frameworks |
| **Clarity** | Layered structure is intuitive to understand |

---

## When to Use Onion Architecture

**Good for:**
- Enterprise applications with complex business logic
- Applications requiring high testability
- Teams familiar with layered architecture concepts
- Long-lived applications that need maintainability

**Consider alternatives when:**
- Building simple CRUD applications
- Prototyping or MVPs where speed matters most
- Small team with limited architecture experience

---

## References

- [The Onion Architecture - Jeffrey Palermo](https://jeffreypalermo.com/2008/07/the-onion-architecture-part-1/)
- [Clean Architecture - Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Onion Architecture in ASP.NET Core](https://code-maze.com/onion-architecture-in-aspnetcore/)
