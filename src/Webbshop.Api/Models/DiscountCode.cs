namespace Webbshop.Api.Models;

// En rabattkod ger en procentuell rabatt på varusumman under sin giltighetsperiod.
// Både första och sista dagen räknas med, i svensk tid.
public class DiscountCode
{
    public string Code { get; set; } = "";
    public decimal Percent { get; set; }
    public DateOnly ValidFrom { get; set; }
    public DateOnly ValidTo { get; set; }
}
