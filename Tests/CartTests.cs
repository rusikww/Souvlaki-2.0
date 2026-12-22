using Souvlaki.Models;
using Xunit;

namespace Souvlaki.Tests;

public class CartTests
{
    private readonly Cart cart = new Cart();
    private readonly Product dish = new Product { Id = 1, Price = 12.35m };

    [Fact]
    public void EmptyTotal()
    {
        Assert.Equal(0m, cart.Total());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(101)]
    public void RejectInvalidQuantity(int value)
    {
        cart.Add(dish);
        Assert.False(cart.SetQuantity(cart.Items[0], value));
        Assert.Equal(1, cart.Items[0].Quantity);
    }

    [Fact]
    public void BlackBoxLimit()
    {
        for (int i = 0; i < 100; i++)
            Assert.True(cart.Add(dish));
        Assert.False(cart.Add(dish));
        Assert.Equal(1235m, cart.Total());
    }

    [Fact]
    public void BlackBoxOrder()
    {
        cart.Add(dish);
        cart.Add(dish);
        dish.Price = 20;
        cart.Add(new Product { Id = 2, Price = 50 });
        Assert.Equal(2, cart.Items.Count);
        Assert.Equal(74.70m, cart.Total());
        Assert.True(cart.RemoveAt(1));
        Assert.Single(cart.Items);
        Assert.Equal(24.70m, cart.Total());
        Assert.False(cart.RemoveAt(1));
        Assert.True(cart.SetQuantity(cart.Items[0], 3));
        Assert.Equal(37.05m, cart.Total());
        Assert.True(cart.RemoveAt(0));
        Assert.Empty(cart.Items);
        Assert.Equal(0m, cart.Total());
        Assert.False(cart.RemoveAt(0));
    }
}
