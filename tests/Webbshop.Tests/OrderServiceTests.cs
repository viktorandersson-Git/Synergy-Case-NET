using Webbshop.Api.Data;
using Microsoft.Extensions.Time.Testing;
using Webbshop.Api.Services;
using Xunit;

namespace Webbshop.Tests;

public class OrderServiceTests
{
    private readonly Store _store;
    private readonly CartService _carts;
    private readonly OrderService _orders;

    public OrderServiceTests()
    {
        // Varje test får en egen, ny butik med samma exempeldata
        _store = Store.CreateWithSampleData();
        _carts = new CartService(_store);
        // Fast tid mitt i december 2026, då rabattkoderna i exempeldatan gäller
        _orders = new OrderService(_store, new FakeTimeProvider(new DateTimeOffset(2026, 12, 15, 12, 0, 0, TimeSpan.Zero)));
    }

    [Fact]
    public void Checkout_WhenItemsAreInStock_CreatesOrderAndReducesStock()
    {
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 2, quantity: 3); // USB-C-laddare, 40 i lager

        var result = _orders.Checkout(cart.Id);

        Assert.True(result.Success);
        Assert.Equal(3 * 249m, result.Value!.Subtotal);
        Assert.Equal(37, _store.Products.Single(p => p.Id == 2).Stock);
    }

    [Fact]
    public void Checkout_WhenQuantityIsMoreThanStock_Fails()
    {
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 1, quantity: 3); // Hörlurar, 2 i lager

        var result = _orders.Checkout(cart.Id);

        Assert.False(result.Success);
        Assert.Equal(2, _store.Products.Single(p => p.Id == 1).Stock);
    }

    [Fact]
    public void Checkout_WhenSameProductIsAddedTwiceAndTotalExceedsStock_Fails()
    {
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 1, quantity: 2); // Hörlurar, 2 i lager
        _carts.AddItem(cart.Id, productId: 1, quantity: 1); // Samma produkt en gång till

        var result = _orders.Checkout(cart.Id);

        Assert.False(result.Success);
        Assert.Empty(_store.Orders);
        Assert.Equal(2, _store.Products.Single(p => p.Id == 1).Stock);
    }

    [Fact]
    public void Checkout_WhenTotalQuantityIsTooLargeForInt_Fails()
    {
        var cart = _carts.CreateCart();
        // Två rader vars sammanlagda antal inte ryms i en int
        _carts.AddItem(cart.Id, productId: 1, quantity: int.MaxValue); // Hörlurar, 2 i lager
        _carts.AddItem(cart.Id, productId: 1, quantity: int.MaxValue);

        var result = _orders.Checkout(cart.Id);

        Assert.False(result.Success);
        Assert.Equal("Det finns bara 2 st Trådlösa hörlurar i lager.", result.Error);
        Assert.Empty(_store.Orders);
        Assert.Equal(2, _store.Products.Single(p => p.Id == 1).Stock);
    }

    [Fact]
    public void Checkout_WhenSubtotalIsBelow500_AddsShipping()
    {
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 3, quantity: 1); // Mobilskal, 149 kr

        var result = _orders.Checkout(cart.Id);

        Assert.Equal(49m, result.Value!.Shipping);
        Assert.Equal(198m, result.Value!.Total);
    }
}
