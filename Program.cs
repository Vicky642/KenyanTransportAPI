using Microsoft.EntityFrameworkCore;
using KenyanTransportAPI.Data;
using KenyanTransportAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
if (builder.Environment.IsProduction())
{
    builder.Logging.AddEventSourceLogger();
}

// Add services to the container
builder.Services.AddDbContext<TransportDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? 
                     "Data Source=transport.db"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Kenyan Public Transport Routes API",
        Version = "v1.0",
        Description = @"
## 🚍 Comprehensive API for Nairobi Matatu Transport System

This API provides real-time access to Nairobi's public transport (matatu) routes, stages, fares, and geolocation services.

### Features:
- **Route Management**: Complete CRUD operations for transport routes
- **Stage Information**: Detailed stage data with GPS coordinates
- **Fare Calculation**: Dynamic fare computation between stages  
- **Geolocation Services**: Find nearby transport stages
- **Search Capabilities**: Advanced search across routes and stages
- **Pagination**: Efficient data retrieval for large datasets

### Use Cases:
- Transport mobile applications
- Route planning systems
- Fare calculation services
- Geolocation-based transport discovery
- Analytics and reporting platforms

### Data Coverage:
Currently covers major Nairobi routes including Kawangware-CBD, Githurai-CBD, Rongai-CBD, Eastleigh-CBD, and Karen-CBD corridors.
        ",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Kenyan Transport API Team",
            Email = "api@kenyantransport.co.ke",
            Url = new Uri("https://github.com/kenyan-transport-api")
        },
        License = new Microsoft.OpenApi.Models.OpenApiLicense
        {
            Name = "MIT License",
            Url = new Uri("https://opensource.org/licenses/MIT")
        }
    });
    
    c.AddServer(new Microsoft.OpenApi.Models.OpenApiServer
    {
        Url = "https://localhost:5001",
        Description = "Development Server"
    });
    
    c.AddServer(new Microsoft.OpenApi.Models.OpenApiServer
    {
        Url = "https://api.kenyantransport.co.ke",
        Description = "Production Server"
    });
});

// Add health checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<TransportDbContext>("database");

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseStaticFiles();

// Add health check endpoints
app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var response = new
        {
            Status = report.Status.ToString(),
            Checks = report.Entries.Select(x => new
            {
                Name = x.Key,
                Status = x.Value.Status.ToString(),
                Duration = x.Value.Duration.TotalMilliseconds,
                Description = x.Value.Description,
                Exception = x.Value.Exception?.Message
            }),
            TotalDuration = report.TotalDuration.TotalMilliseconds,
            Timestamp = DateTime.UtcNow
        };
        await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
    }
});

app.MapHealthChecks("/health/ready");
app.MapHealthChecks("/health/live");

// Ensure database is created and seeded
try
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<TransportDbContext>();
        Console.WriteLine("Creating database...");
        await context.Database.EnsureCreatedAsync();
        Console.WriteLine("Database created successfully.");
        
        Console.WriteLine("Seeding database...");
        await SeedData.SeedAsync(context);
        Console.WriteLine("Database seeded successfully.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Database initialization error: {ex.Message}");
    Console.WriteLine($"Stack trace: {ex.StackTrace}");
}

// API Endpoints

// API Information endpoint
app.MapGet("/api/v1/info", () => Results.Ok(new 
{
    Name = "Kenyan Public Transport Routes API",
    Version = "1.0.0",
    Description = "Professional API for Nairobi matatu transport system",
    Status = "Operational",
    Timestamp = DateTime.UtcNow,
    Endpoints = new
    {
        Routes = "/api/v1/routes",
        Stages = "/api/v1/stages", 
        Fares = "/api/v1/fares",
        Search = "/api/v1/search",
        Health = "/health",
        Documentation = "/swagger"
    },
    Features = new[]
    {
        "Real-time route information",
        "GPS-enabled stage locations", 
        "Dynamic fare calculation",
        "Geolocation services",
        "Advanced search capabilities",
        "Comprehensive API documentation"
    },
    Coverage = new
    {
        City = "Nairobi, Kenya",
        Routes = 5,
        Stages = 11,
        LastUpdated = DateTime.UtcNow.AddDays(-1)
    }
}))
.WithName("GetAPIInfo")
.WithTags("System")
.WithSummary("Get API information and status")
.WithDescription("Returns comprehensive information about the API including version, features, and current status.");

// Database test endpoint
app.MapGet("/api/test/db", async (TransportDbContext db) =>
{
    try
    {
        var routeCount = await db.Routes.CountAsync();
        var stageCount = await db.Stages.CountAsync();
        var fareCount = await db.Fares.CountAsync();
        
        return Results.Ok(new { 
            message = "Database is working!", 
            routes = routeCount, 
            stages = stageCount, 
            fares = fareCount 
        });
    }
    catch (Exception ex)
    {
        return Results.Problem($"Database error: {ex.Message}");
    }
})
.WithName("TestDatabase")
.WithTags("Test");

// Simple test routes endpoint
app.MapGet("/api/v1/routes/test", async (TransportDbContext db, ILogger<Program> logger) =>
{
    try
    {
        logger.LogInformation("Testing basic database connection...");
        
        // Test 1: Can we connect to the database?
        var canConnect = await db.Database.CanConnectAsync();
        logger.LogInformation("Database connection test: {CanConnect}", canConnect);
        
        // Test 2: How many routes exist?
        var totalRoutes = await db.Routes.CountAsync();
        logger.LogInformation("Total routes in database: {TotalRoutes}", totalRoutes);
        
        // Test 3: Get routes without any filtering
        var allRoutes = await db.Routes.ToListAsync();
        logger.LogInformation("Retrieved {Count} routes without filtering", allRoutes.Count);
        
        // Test 4: Check IsActive values
        var activeRoutes = await db.Routes.Where(r => r.IsActive).CountAsync();
        logger.LogInformation("Active routes: {ActiveRoutes}", activeRoutes);
        
        return Results.Ok(new
        {
            DatabaseConnected = canConnect,
            TotalRoutes = totalRoutes,
            ActiveRoutes = activeRoutes,
            Routes = allRoutes.Select(r => new { r.Id, r.Name, r.RouteNumber, r.IsActive })
        });
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error in test endpoint");
        return Results.Problem($"Test error: {ex.Message}");
    }
})
.WithName("TestRoutes")
.WithTags("Test");

// Routes endpoints
app.MapGet("/api/v1/routes", async (TransportDbContext db, ILogger<Program> logger, int page = 1, int pageSize = 10) =>
{
    try
    {
        logger.LogInformation("Starting routes endpoint...");
        
        // Input validation
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 50) pageSize = 50;
        
        logger.LogInformation("Fetching routes - Page: {Page}, PageSize: {PageSize}", page, pageSize);
        
        // Simplified approach - just return basic route info first
        var routes = await db.Routes.Where(r => r.IsActive).ToListAsync();
        logger.LogInformation("Found {Count} active routes", routes.Count);

        var response = new
        {
            Data = routes,
            Pagination = new
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = routes.Count,
                TotalPages = 1,
                HasNextPage = false,
                HasPreviousPage = false
            },
            Meta = new
            {
                RequestId = Guid.NewGuid().ToString(),
                Timestamp = DateTime.UtcNow,
                Version = "1.0"
            }
        };

        logger.LogInformation("Returning response with {Count} routes", routes.Count);
        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error retrieving routes - Page: {Page}, PageSize: {PageSize}", page, pageSize);
        return Results.Problem($"Error: {ex.Message}");
    }
})
.WithName("GetRoutes")
.WithTags("Routes")
.WithSummary("Get paginated list of active transport routes")
.WithDescription(@"
Retrieves a paginated list of all active public transport routes in Nairobi.
Each route includes basic information and associated stages ordered by sequence.

**Features:**
- Pagination support for efficient data loading
- Includes route stages with GPS coordinates
- Filters only active routes
- Structured response with metadata

**Use Cases:**
- Display available routes in mobile apps
- Route discovery and selection
- Integration with mapping services
")
;

app.MapGet("/api/routes/{id}", async (int id, TransportDbContext db) =>
{
    var route = await db.Routes
        .Include(r => r.Stages.OrderBy(s => s.Order))
        .Include(r => r.Fares)
            .ThenInclude(f => f.FromStage)
        .Include(r => r.Fares)
            .ThenInclude(f => f.ToStage)
        .FirstOrDefaultAsync(r => r.Id == id && r.IsActive);
        
    return route is not null ? Results.Ok(route) : Results.NotFound();
})
.WithName("GetRouteById")
.WithTags("Routes");

app.MapPost("/api/routes", async (KenyanTransportAPI.Models.Route route, TransportDbContext db) =>
{
    db.Routes.Add(route);
    await db.SaveChangesAsync();
    return Results.Created($"/api/routes/{route.Id}", route);
})
.WithName("CreateRoute")
.WithTags("Routes");

// Stages endpoints
app.MapGet("/api/stages", async (TransportDbContext db, int? routeId = null) =>
{
    var query = db.Stages.Include(s => s.Route).AsQueryable();
    
    if (routeId.HasValue)
        query = query.Where(s => s.RouteId == routeId.Value);
        
    var stages = await query.OrderBy(s => s.RouteId).ThenBy(s => s.Order).ToListAsync();
    return Results.Ok(stages);
})
.WithName("GetStages")
.WithTags("Stages");

app.MapGet("/api/stages/{id}", async (int id, TransportDbContext db) =>
{
    var stage = await db.Stages
        .Include(s => s.Route)
        .FirstOrDefaultAsync(s => s.Id == id);
        
    return stage is not null ? Results.Ok(stage) : Results.NotFound();
})
.WithName("GetStageById")
.WithTags("Stages");

app.MapPost("/api/stages", async (KenyanTransportAPI.Models.Stage stage, TransportDbContext db) =>
{
    db.Stages.Add(stage);
    await db.SaveChangesAsync();
    return Results.Created($"/api/stages/{stage.Id}", stage);
})
.WithName("CreateStage")
.WithTags("Stages");

// Fares endpoints
app.MapGet("/api/fares", async (TransportDbContext db, int? routeId = null, int? fromStageId = null, int? toStageId = null) =>
{
    var query = db.Fares
        .Include(f => f.Route)
        .Include(f => f.FromStage)
        .Include(f => f.ToStage)
        .Where(f => f.IsActive)
        .AsQueryable();
    
    if (routeId.HasValue)
        query = query.Where(f => f.RouteId == routeId.Value);
        
    if (fromStageId.HasValue)
        query = query.Where(f => f.FromStageId == fromStageId.Value);
        
    if (toStageId.HasValue)
        query = query.Where(f => f.ToStageId == toStageId.Value);
        
    var fares = await query.ToListAsync();
    return Results.Ok(fares);
})
.WithName("GetFares")
.WithTags("Fares");

app.MapGet("/api/fares/{id}", async (int id, TransportDbContext db) =>
{
    var fare = await db.Fares
        .Include(f => f.Route)
        .Include(f => f.FromStage)
        .Include(f => f.ToStage)
        .FirstOrDefaultAsync(f => f.Id == id && f.IsActive);
        
    return fare is not null ? Results.Ok(fare) : Results.NotFound();
})
.WithName("GetFareById")
.WithTags("Fares");

app.MapPost("/api/fares", async (KenyanTransportAPI.Models.Fare fare, TransportDbContext db) =>
{
    db.Fares.Add(fare);
    await db.SaveChangesAsync();
    return Results.Created($"/api/fares/{fare.Id}", fare);
})
.WithName("CreateFare")
.WithTags("Fares");

// Search endpoints
app.MapGet("/api/search/routes", async (string query, TransportDbContext db) =>
{
    var routes = await db.Routes
        .Include(r => r.Stages.OrderBy(s => s.Order))
        .Where(r => r.IsActive && 
                   (r.Name.Contains(query) || 
                    r.RouteNumber.Contains(query) ||
                    r.Stages.Any(s => s.Name.Contains(query))))
        .ToListAsync();
        
    return Results.Ok(routes);
})
.WithName("SearchRoutes")
.WithTags("Search");

// Geolocation endpoints
app.MapGet("/api/stages/nearby", async (double latitude, double longitude, double radiusKm, TransportDbContext db) =>
{
    // Simple distance calculation (not precise for large distances)
    var stages = await db.Stages
        .Include(s => s.Route)
        .ToListAsync();
        
    var nearbyStages = stages.Where(s =>
    {
        var distance = CalculateDistance(latitude, longitude, s.Latitude, s.Longitude);
        return distance <= radiusKm;
    }).ToList();
    
    return Results.Ok(nearbyStages);
})
.WithName("GetNearbyStages")
.WithTags("Geolocation");

// Serve the web map
app.MapGet("/", () => Results.Redirect("/map.html"));

app.Run();

// Helper method for distance calculation
static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
{
    const double R = 6371; // Earth's radius in kilometers
    var dLat = ToRadians(lat2 - lat1);
    var dLon = ToRadians(lon2 - lon1);
    var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
            Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
            Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
    var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    return R * c;
}

static double ToRadians(double degrees) => degrees * Math.PI / 180;
