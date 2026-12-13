using Webbshop.Api.Models;

namespace Webbshop.Api.Data;

// Enkel lagring i minnet. I riktig drift skulle det här vara en databas,
// men för det här projektet räcker det. Allt nollställs när appen startas om.
public class Store
{
    public List<Product> Products { get; } = new();
    public List<Cart> Carts { get; } = new();
    public List<Order> Orders { get; } = new();
    public List<DiscountCode> DiscountCodes { get; } = new();

    private int _nextOrderId = 1000;

    public int NextOrderId() => _nextOrderId++;

    public static Store CreateWithSampleData()
    {
        var store = new Store();
        store.Products.AddRange(new[]
        {
            new Product { Id = 1, Name = "Trådlösa hörlurar", Price = 899m, Stock = 2 },
            new Product { Id = 2, Name = "USB-C-laddare 30W", Price = 249m, Stock = 40 },
            new Product { Id = 3, Name = "Mobilskal, svart", Price = 149m, Stock = 25 },
            new Product { Id = 4, Name = "Powerbank 10 000 mAh", Price = 399m, Stock = 8 },
        });
        store.DiscountCodes.AddRange(new[]
        {
            new DiscountCode { Code = "JUL20", Percent = 20m, ValidFrom = new DateOnly(2026, 12, 1), ValidTo = new DateOnly(2026, 12, 31) },
            new DiscountCode { Code = "JUL10", Percent = 10m, ValidFrom = new DateOnly(2026, 12, 1), ValidTo = new DateOnly(2026, 12, 31) },
        });
        return store;
    }
}
