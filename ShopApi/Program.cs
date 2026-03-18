using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=shop.db"));

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS for Vite dev server
builder.Services.AddCors(o =>
    o.AddDefaultPolicy(p => p.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// Serve static files (for images in the wwwroot)
app.UseStaticFiles();  

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // Create DB and tables immediately without migrations
    db.Database.EnsureCreated();
    
    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product {
                Name = "New Balance Neutral Runner",
                Description = "Matte sand finish. Lightweight foam.",
                Price = 1499m,
                Stock = 15,
                Image = "/shoes/newbalance.jpg"
            },
            new Product {
                Name = "Dr Martens High",
                Description = "Stone grey suede. Sleek silhouette.",
                Price = 1899m,
                Stock = 8,
                Image = "/shoes/drmartens.png"
            },
            new Product {
                Name = "Yeezy Slide",
                Description = "Textured EVA. Cloud comfort.",
                Price = 799m,
                Stock = 25,
                Image = "/shoes/yeezyslides1.png"

            },
            new Product {
                Name = "Low Profile Knit",
                Description = "Breathable knit upper with cushioned sole.",
                Price = 1299m,
                Stock = 20,
                Image = "/shoes/knitshoe.png"
            },
            new Product {
                Name = "Converse High",
                Description = "Premium upper with reinforced heel.",
                Price = 1699m,
                Stock = 6,
                Image = "/shoes/converse1.png"
            },
            new Product {
                Name = "Nike Air Zoom Lite",
                Description = "Soft mesh upper with responsive cushioning.",
                Price = 1599m,
                Stock = 18,
                Image = "/shoes/nike1.png"
            },
            new Product {
                Name = "Adidas UltraBoost Core",
                Description = "Boost midsole with adaptive knit support.",
                Price = 1799m,
                Stock = 12,
                Image = "/shoes/ultraboost1.png"
            },
            new Product {
                Name = "Puma Street Classic",
                Description = "Smooth leather finish with flexible outsole.",
                Price = 999m,
                Stock = 22,
                Image = "/shoes/puma1.png"
            },
            new Product {
                Name = "Reebok Trail Runner",
                Description = "Durable grip sole and weather-ready upper.",
                Price = 1399m,
                Stock = 10,
                Image = "/shoes/reebok1.png"
            },
            new Product {
                Name = "Vans Slip-On Canvas",
                Description = "Minimalist canvas with padded collar.",
                Price = 899m,
                Stock = 30,
                Image = "/shoes/vans1.png"
            }
             
        );
        db.SaveChanges();
        Console.WriteLine("Seeded shoe products.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.MapControllers();
app.Run();
