using Microsoft.EntityFrameworkCore;

namespace Souvlaki.Models;

public class SouvlakiContext : DbContext
{
    public SouvlakiContext(DbContextOptions<SouvlakiContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Employee> Employees { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<PaymentMethod> PaymentMethods { get; set; } = null!;
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<OrderItem> OrderItems { get; set; } = null!;
    public DbSet<Payment> Payments { get; set; } = null!;

    public DbSet<UserAccount> Users { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserAccount>().HasKey("Login");
        modelBuilder.Entity<UserAccount>().Property("Login").HasMaxLength(40);
        modelBuilder.Entity<UserAccount>().Property("Salt").HasMaxLength(24);
        modelBuilder.Entity<UserAccount>().Property("PasswordHash").HasMaxLength(44);

        modelBuilder.Entity<Product>().HasOne<Category>().WithMany().HasForeignKey(x => x.CategoryId);
        modelBuilder.Entity<Product>().Property(x => x.Price).HasPrecision(10, 2);
        modelBuilder.Entity<Order>().Property(x => x.Status).HasMaxLength(20).HasDefaultValue("Новый");
        modelBuilder.Entity<Order>().HasOne<Customer>().WithMany().HasForeignKey(x => x.CustomerId);
        modelBuilder.Entity<Order>().HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId);
        modelBuilder.Entity<OrderItem>().HasOne<Order>().WithMany().HasForeignKey(x => x.OrderId);
        modelBuilder.Entity<OrderItem>().HasOne<Product>().WithMany().HasForeignKey(x => x.ProductId);
        modelBuilder.Entity<OrderItem>().Property(x => x.Price).HasPrecision(10, 2);
        modelBuilder.Entity<Payment>().HasOne<Order>().WithMany().HasForeignKey(x => x.OrderId);
        modelBuilder.Entity<Payment>().HasOne<PaymentMethod>().WithMany().HasForeignKey(x => x.PaymentMethodId);
        modelBuilder.Entity<Payment>().Property(x => x.Amount).HasPrecision(10, 2);
    }
}
