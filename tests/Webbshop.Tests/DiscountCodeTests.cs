using Microsoft.Extensions.Time.Testing;
using Webbshop.Api.Data;
using Webbshop.Api.Services;
using Xunit;

namespace Webbshop.Tests;

public class DiscountCodeTests
{
    private readonly Store _store;
    private readonly CartService _carts;
    private readonly FakeTimeProvider _time;
    private readonly OrderService _orders;

    public DiscountCodeTests()
    {
        _store = Store.CreateWithSampleData();
        _carts = new CartService(_store);
        // Fast tid mitt i december 2026, då JUL20 och JUL10 gäller
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 15, 12, 0, 0, TimeSpan.Zero));
        _orders = new OrderService(_store, _time);
    }

    [Fact]
    public void Checkout_WithValidCode_AppliesDiscountToOrder()
    {
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 1, quantity: 1); // Hörlurar, 899 kr

        var result = _orders.Checkout(cart.Id, "JUL20");

        Assert.True(result.Success);
        Assert.Equal("JUL20", result.Value!.DiscountCode);
        Assert.Equal(179.80m, result.Value.Discount);
        Assert.Equal(0m, result.Value.Shipping);
        Assert.Equal(719.20m, result.Value.Total);
    }

    [Fact]
    public void Checkout_WithCodeInLowerCaseAndSpaces_AppliesDiscount()
    {
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 1, quantity: 1);

        var result = _orders.Checkout(cart.Id, " jul20 ");

        Assert.True(result.Success);
        Assert.Equal("JUL20", result.Value!.DiscountCode);
        Assert.Equal(179.80m, result.Value.Discount);
    }

    [Fact]
    public void Checkout_WhenDiscountTakesAmountBelow500_AddsShipping()
    {
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 4, quantity: 1); // Powerbank, 399 kr
        _carts.AddItem(cart.Id, productId: 3, quantity: 1); // Mobilskal, 149 kr

        var result = _orders.Checkout(cart.Id, "JUL20");

        Assert.True(result.Success);
        Assert.Equal(548m, result.Value!.Subtotal);
        Assert.Equal(109.60m, result.Value.Discount);
        Assert.Equal(49m, result.Value.Shipping);
        Assert.Equal(487.40m, result.Value.Total);
    }

    [Fact]
    public void Checkout_WithUnknownCode_Fails()
    {
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 1, quantity: 1);

        var result = _orders.Checkout(cart.Id, "JUL99");

        Assert.False(result.Success);
        Assert.Equal("Rabattkoden JUL99 finns inte.", result.Error);
        Assert.Empty(_store.Orders);
        Assert.Equal(2, _store.Products.Single(p => p.Id == 1).Stock);
    }

    [Fact]
    public void Checkout_WithCodeOutsideValidPeriod_Fails()
    {
        _time.SetUtcNow(new DateTimeOffset(2027, 1, 1, 12, 0, 0, TimeSpan.Zero));
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 1, quantity: 1);

        var result = _orders.Checkout(cart.Id, "JUL20");

        Assert.False(result.Success);
        Assert.Equal("Rabattkoden JUL20 är inte aktiv.", result.Error);
        Assert.Empty(_store.Orders);
        Assert.Equal(2, _store.Products.Single(p => p.Id == 1).Stock);
    }

    // Gränsfallen kring midnatt: i UTC är det fortfarande 31 december, men i svensk tid (UTC+1) har dagen redan bytts.
    [Fact]
    public void Checkout_OnLastDayLateEveningSwedishTime_AppliesDiscount()
    {
        _time.SetUtcNow(new DateTimeOffset(2026, 12, 31, 22, 30, 0, TimeSpan.Zero)); // 23:30 svensk tid den 31/12
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 1, quantity: 1);

        var result = _orders.Checkout(cart.Id, "JUL20");

        Assert.True(result.Success);
        Assert.Equal(179.80m, result.Value!.Discount);
    }

    [Fact]
    public void Checkout_JustAfterMidnightSwedishTimeOnNewYear_Fails()
    {
        _time.SetUtcNow(new DateTimeOffset(2026, 12, 31, 23, 30, 0, TimeSpan.Zero)); // 00:30 svensk tid den 1/1
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 1, quantity: 1);

        var result = _orders.Checkout(cart.Id, "JUL20");

        Assert.False(result.Success);
        Assert.Equal("Rabattkoden JUL20 är inte aktiv.", result.Error);
    }
}
