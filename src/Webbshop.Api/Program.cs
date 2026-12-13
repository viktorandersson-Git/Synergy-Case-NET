using Webbshop.Api.Data;
using Webbshop.Api.Models;
using Webbshop.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(Store.CreateWithSampleData());
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();

// ---------- Produkter ----------

app.MapGet("/products", (Store store) => store.Products);

app.MapGet("/products/{id:int}", (int id, Store store) =>
{
    var product = store.Products.FirstOrDefault(p => p.Id == id);
    return product is null ? Results.NotFound() : Results.Ok(product);
});

// ---------- Varukorg ----------

app.MapPost("/carts", (CartService carts) =>
{
    var cart = carts.CreateCart();
    return Results.Created($"/carts/{cart.Id}", cart);
});

app.MapGet("/carts/{cartId:guid}", (Guid cartId, CartService carts) =>
{
    var cart = carts.GetCart(cartId);
    return cart is null ? Results.NotFound() : Results.Ok(cart);
});

app.MapPost("/carts/{cartId:guid}/items", (Guid cartId, AddItemRequest request, CartService carts) =>
{
    var result = carts.AddItem(cartId, request.ProductId, request.Quantity);
    return result.Success ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
});

app.MapDelete("/carts/{cartId:guid}/items/{productId:int}", (Guid cartId, int productId, CartService carts) =>
{
    var result = carts.RemoveItem(cartId, productId);
    return result.Success ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
});

// ---------- Order ----------

// Body är valfri: { "discountCode": "JUL20" }
app.MapPost("/carts/{cartId:guid}/checkout", (Guid cartId, CheckoutRequest? request, OrderService orders) =>
{
    var result = orders.Checkout(cartId, request?.DiscountCode);
    return result.Success
        ? Results.Created($"/orders/{result.Value!.Id}", result.Value)
        : Results.BadRequest(new { error = result.Error });
});

app.MapGet("/orders/{id:int}", (int id, OrderService orders) =>
{
    var order = orders.GetOrder(id);
    return order is null ? Results.NotFound() : Results.Ok(order);
});

// ---------- Admin ----------

// TODO: lägg till inloggning innan vi går live
app.MapPut("/admin/products/{id:int}", (int id, UpdateProductRequest request, Store store) =>
{
    var product = store.Products.FirstOrDefault(p => p.Id == id);
    if (product is null) return Results.NotFound();

    product.Price = request.Price;
    product.Stock = request.Stock;
    return Results.Ok(product);
});

app.Run();

public record AddItemRequest(int ProductId, int Quantity);
public record UpdateProductRequest(decimal Price, int Stock);
public record CheckoutRequest(string? DiscountCode);

// Gör Program synlig för testprojektet
public partial class Program { }
