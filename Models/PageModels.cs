namespace Souvlaki.Models;

public class MenuPage
{
    public List<Product> Products { get; set; } = new List<Product>();
    public List<Category> Categories { get; set; } = new List<Category>();
    public string Search { get; set; } = "";
    public int CategoryId { get; set; }
    public string Sort { get; set; } = "";
}

public class OrderPage
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int EmployeeId { get; set; }
    public int PaymentMethodId { get; set; }
    public string Status { get; set; } = "Новый";
    public List<Customer> Customers { get; set; } = new List<Customer>();
    public List<Employee> Employees { get; set; } = new List<Employee>();
    public List<PaymentMethod> Methods { get; set; } = new List<PaymentMethod>();
    public List<Product> Products { get; set; } = new List<Product>();
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();

    public decimal Total()
    {
        decimal sum = 0;
        foreach (OrderItem item in Items)
            sum += item.Price * item.Quantity;
        return sum;
    }

    public string ProductName(int id)
    {
        foreach (Product product in Products)
            if (product.Id == id)
                return product.Name;
        return "Блюдо";
    }
}

public class OrderRow
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Customer { get; set; } = "";
    public string Employee { get; set; } = "";
    public string Dishes { get; set; } = "";
    public string Payment { get; set; } = "";
    public decimal Total { get; set; }
    public string Status { get; set; } = "";
}

public class DirectoryRow
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
}

public class DirectoryPage
{
    public string Section { get; set; } = "";
    public string Search { get; set; } = "";
    public string Title { get; set; } = "";
    public List<DirectoryRow> Rows { get; set; } = new List<DirectoryRow>();
    public List<Category> Categories { get; set; } = new List<Category>();
}
