using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMemoryCache();
builder.Services.AddCors(o => o.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));
var app = builder.Build();
app.UseCors("AllowAll");

public record CategoryDto(int Id, string Name);
public record ProductDto(int Id, string Name, double Price, int Stock, CategoryDto Category);

var products = new List<ProductDto>
{
    new(1, "Laptop", 1200.50, 25, new CategoryDto(101, "Electronics")),
    new(2, "Headphones", 50.00, 100, new CategoryDto(102, "Accessories"))
};
const string CacheKey = "products";

app.MapGet("/api/productlist", async (IMemoryCache cache) =>
{
    if (!cache.TryGetValue(CacheKey, out List<ProductDto> list))
    {
        await Task.Delay(50);
        list = products.ToList();
        cache.Set(CacheKey, list, TimeSpan.FromSeconds(30));
    }
    return Results.Ok(list);
});

app.MapPost("/api/productlist", (ProductDto p, IMemoryCache cache) =>
{
    products.Add(p);
    cache.Remove(CacheKey);
    return Results.Created("", p);
});

app.Run();
