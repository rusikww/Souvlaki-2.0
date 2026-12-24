namespace Souvlaki.Models;

public class AdminPage
{
    public List<Product> Products { get; set; } = new List<Product>();
    public List<Category> Categories { get; set; } = new List<Category>();
    public List<Order> Orders { get; set; } = new List<Order>();
    public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public List<Customer> Customers { get; set; } = new List<Customer>();
    public List<Employee> Employees { get; set; } = new List<Employee>();
    public List<Payment> Payments { get; set; } = new List<Payment>();
    public List<PaymentMethod> PaymentMethods { get; set; } = new List<PaymentMethod>();
}
