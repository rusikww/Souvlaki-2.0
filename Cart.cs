using Souvlaki.Models;

namespace Souvlaki;

public class Cart
{
    public List<OrderItem> Items { get; } = new List<OrderItem>();

    public bool Add(Product product)
    {
        foreach (OrderItem item in Items)
        {
            if (item.ProductId == product.Id)
                return SetQuantity(item, item.Quantity + 1);
        }

        Items.Add(new OrderItem { ProductId = product.Id, Price = product.Price, Quantity = 1 });
        return true;
    }

    public bool SetQuantity(OrderItem item, int quantity)
    {
        if (quantity < 1 || quantity > 100 || !Items.Contains(item))
            return false;

        item.Quantity = quantity;
        return true;
    }

    public bool RemoveAt(int index)
    {
        if (index < 0 || index >= Items.Count)
            return false;

        Items.RemoveAt(index);
        return true;
    }

    public decimal Total()
    {
        decimal sum = 0;
        foreach (OrderItem item in Items)
            sum += item.Price * item.Quantity;
        return sum;
    }
}
