namespace Souvlaki.Models;

public class OrderPage
{
    public Cart Cart { get; set; } = new Cart();
    public List<Product> Products { get; set; } = new List<Product>();
    public List<Customer> Customers { get; set; } = new List<Customer>();
    public List<Employee> Employees { get; set; } = new List<Employee>();
    public List<PaymentMethod> PaymentMethods { get; set; } = new List<PaymentMethod>();
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public int EmployeeId { get; set; }
    public int PaymentMethodId { get; set; }
    public string Status { get; set; } = "Новый";
}
