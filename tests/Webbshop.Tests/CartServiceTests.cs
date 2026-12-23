using Webbshop.Api.Data;
using Webbshop.Api.Services;
using Xunit;

namespace Webbshop.Tests;

public class CartServiceTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddItem_WhenQuantityIsLessThanOne_Fails(int quantity)
    {
        var carts = new CartService(Store.CreateWithSampleData());
        var cart = carts.CreateCart();

        var result = carts.AddItem(cart.Id, productId: 1, quantity: quantity);

        Assert.False(result.Success);
        Assert.Equal("Antal måste vara minst 1.", result.Error);
        Assert.Empty(cart.Items);
    }
}
