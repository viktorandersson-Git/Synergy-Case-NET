using Webbshop.Api.Data;
using Webbshop.Api.Models;

namespace Webbshop.Api.Services;

public class OrderService
{
    private readonly Store _store;
    private readonly TimeProvider _time;

    public OrderService(Store store, TimeProvider time)
    {
        _store = store;
        _time = time;
    }

    public Order? GetOrder(int orderId)
    {
        return _store.Orders.FirstOrDefault(o => o.Id == orderId);
    }

    public Result<Order> Checkout(Guid cartId, string? discountCode = null)
    {
        var cart = _store.Carts.FirstOrDefault(c => c.Id == cartId);
        if (cart == null)
            return Result<Order>.Fail("Varukorgen finns inte.");

        if (cart.IsCheckedOut)
            return Result<Order>.Fail("Varukorgen är redan utcheckad.");

        if (cart.Items.Count == 0)
            return Result<Order>.Fail("Varukorgen är tom.");

        // Rabattkoden kontrolleras före lagersaldot, så att utcheckningen med fel kod nekas utan att något ändras.
        DiscountCode? code = null;
        if (!string.IsNullOrWhiteSpace(discountCode))
        {
            var normalizedCode = discountCode.Trim().ToUpperInvariant();
            code = _store.DiscountCodes.FirstOrDefault(d => d.Code == normalizedCode);
            if (code == null)
                return Result<Order>.Fail($"Rabattkoden {normalizedCode} finns inte.");
            if (!IsActive(code))
                return Result<Order>.Fail($"Rabattkoden {code.Code} är inte aktiv.");
        }

        // Kontrollera att allt finns i lager innan vi skapar ordern.
        // Samma produkt kan ligga på flera rader, så antalet räknas ihop per produkt.
        foreach (var productLines in cart.Items.GroupBy(i => i.ProductId))
        {
            var product = _store.Products.First(p => p.Id == productLines.Key);
            // long, eftersom summan av flera rader kan bli större än en int rymmer.
            var totalQuantity = productLines.Sum(i => (long)i.Quantity);
            if (totalQuantity > product.Stock)
                return Result<Order>.Fail($"Det finns bara {product.Stock} st {product.Name} i lager.");
        }

        var order = new Order
        {
            Id = _store.NextOrderId(),
            CartId = cart.Id,
            CreatedAt = _time.GetUtcNow().UtcDateTime
        };

        foreach (var item in cart.Items)
        {
            var product = _store.Products.First(p => p.Id == item.ProductId);
            product.Stock -= item.Quantity;

            order.Lines.Add(new OrderLine
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = item.Quantity
            });
        }

        order.Subtotal = order.Lines.Sum(l => l.UnitPrice * l.Quantity);
        // Rabatten dras på varusumman. Fraktgränsen räknas på beloppet efter rabatt.
        order.DiscountCode = code?.Code;
        order.Discount = code == null
            ? 0
            : Math.Round(order.Subtotal * code.Percent / 100m, 2, MidpointRounding.AwayFromZero);
        var subtotalAfterDiscount = order.Subtotal - order.Discount;
        order.Shipping = subtotalAfterDiscount >= 500 ? 0 : 49;
        order.Total = subtotalAfterDiscount + order.Shipping;

        cart.IsCheckedOut = true;
        _store.Orders.Add(order);

        return Result<Order>.Ok(order);
    }

    private static readonly TimeZoneInfo SwedishTime = TimeZoneInfo.FindSystemTimeZoneById("Europe/Stockholm");

    // Giltighetsperioden gäller hela dagar i svensk tid, med både första och sista dagen.
    private bool IsActive(DiscountCode code)
    {
        var swedishNow = TimeZoneInfo.ConvertTime(_time.GetUtcNow(), SwedishTime);
        var today = DateOnly.FromDateTime(swedishNow.DateTime);
        return today >= code.ValidFrom && today <= code.ValidTo;
    }
}
