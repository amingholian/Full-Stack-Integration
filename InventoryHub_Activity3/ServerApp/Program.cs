using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorWasm", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();
app.UseCors("AllowBlazorWasm");

// DTOs
public record CategoryDto(int Id, string Name);
public record ProductDto(
    int Id,
    string Name,
    double Price,
    int Stock,
    CategoryDto Category
);

// Sample data with nested category
var products = new List<ProductDto>
{
    new(1, "Laptop", 1200.50, 25, new CategoryDto(101, "Electronics")),
    new(2, "Headphones", 50.00, 100, new CategoryDto(102, "Accessories"))
};

// GET /api/productlist
app.MapGet("/api/productlist", () => Results.Ok(products));

// POST /api/productlist (optional - from Activity 3)
app.MapPost("/api/productlist", (ProductDto product) =>
{
    var context = new ValidationContext(product);
    var results = new List<ValidationResult>();
    if (!Validator.TryValidateObject(product, context, results, true))
        return Results.BadRequest(results.Select(r => r.ErrorMessage));

    products.Add(product);
    return Results.Created("", product);
});

app.Run();
