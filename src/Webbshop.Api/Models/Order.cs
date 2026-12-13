namespace Webbshop.Api.Models;

public class Order
{
    public int Id { get; set; }
    public Guid CartId { get; set; }
    public List<OrderLine> Lines { get; set; } = new();
    public decimal Subtotal { get; set; }
    public string? DiscountCode { get; set; }
    public decimal Discount { get; set; }
    public decimal Shipping { get; set; }
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class OrderLine
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}
