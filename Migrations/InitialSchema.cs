using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Souvlaki.Models;

namespace Souvlaki.Migrations;
internal static class InitialSchema
{

    internal static void BuildSchema(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);
        modelBuilder.UseIdentityColumns();

        modelBuilder.Entity("Souvlaki.Models.Customer", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<int>("Id").UseIdentityColumn();
            b.Property<string>("Name").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<string>("Phone").IsRequired().HasColumnType("nvarchar(max)");
            b.HasKey("Id");

            b.ToTable("Customers");
        });

        modelBuilder.Entity("Souvlaki.Models.Employee", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<int>("Id").UseIdentityColumn();
            b.Property<string>("Name").IsRequired().HasColumnType("nvarchar(max)");
            b.HasKey("Id");

            b.ToTable("Employees");
        });

        modelBuilder.Entity("Souvlaki.Models.Category", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<int>("Id").UseIdentityColumn();
            b.Property<string>("Name").IsRequired().HasColumnType("nvarchar(max)");
            b.HasKey("Id");

            b.ToTable("Categories");
        });

        modelBuilder.Entity("Souvlaki.Models.PaymentMethod", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<int>("Id").UseIdentityColumn();
            b.Property<string>("Name").IsRequired().HasColumnType("nvarchar(max)");
            b.HasKey("Id");

            b.ToTable("PaymentMethods");
        });

        modelBuilder.Entity("Souvlaki.Models.Product", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<int>("Id").UseIdentityColumn();
            b.Property<string>("Name").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<decimal>("Price").HasPrecision(10, 2).HasColumnType("decimal(10,2)");
            b.Property<int>("CategoryId").HasColumnType("int");
            b.HasKey("Id");
            b.HasIndex("CategoryId");
            b.ToTable("Products");
        });

        modelBuilder.Entity("Souvlaki.Models.Order", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<int>("Id").UseIdentityColumn();
            b.Property<DateTime>("Date").HasColumnType("datetime2");
            b.Property<int>("CustomerId").HasColumnType("int");
            b.Property<int>("EmployeeId").HasColumnType("int");
            b.HasKey("Id");
            b.HasIndex("CustomerId");
            b.HasIndex("EmployeeId");
            b.ToTable("Orders");
        });

        modelBuilder.Entity("Souvlaki.Models.OrderItem", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<int>("Id").UseIdentityColumn();
            b.Property<int>("OrderId").HasColumnType("int");
            b.Property<int>("ProductId").HasColumnType("int");
            b.Property<int>("Quantity").HasColumnType("int");
            b.Property<decimal>("Price").HasPrecision(10, 2).HasColumnType("decimal(10,2)");
            b.HasKey("Id");
            b.HasIndex("OrderId");
            b.HasIndex("ProductId");
            b.ToTable("OrderItems");
        });

        modelBuilder.Entity("Souvlaki.Models.Payment", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<int>("Id").UseIdentityColumn();
            b.Property<int>("OrderId").HasColumnType("int");
            b.Property<int>("PaymentMethodId").HasColumnType("int");
            b.Property<decimal>("Amount").HasPrecision(10, 2).HasColumnType("decimal(10,2)");
            b.HasKey("Id");
            b.HasIndex("OrderId");
            b.HasIndex("PaymentMethodId");
            b.ToTable("Payments");
        });

        modelBuilder.Entity("Souvlaki.Models.Product", b =>
        {
            b.HasOne("Souvlaki.Models.Category", null).WithMany().HasForeignKey("CategoryId").OnDelete(DeleteBehavior.Cascade).IsRequired();
        });

        modelBuilder.Entity("Souvlaki.Models.Order", b =>
        {
            b.HasOne("Souvlaki.Models.Customer", null).WithMany().HasForeignKey("CustomerId").OnDelete(DeleteBehavior.Cascade).IsRequired();
            b.HasOne("Souvlaki.Models.Employee", null).WithMany().HasForeignKey("EmployeeId").OnDelete(DeleteBehavior.Cascade).IsRequired();
        });

        modelBuilder.Entity("Souvlaki.Models.OrderItem", b =>
        {
            b.HasOne("Souvlaki.Models.Order", null).WithMany().HasForeignKey("OrderId").OnDelete(DeleteBehavior.Cascade).IsRequired();
            b.HasOne("Souvlaki.Models.Product", null).WithMany().HasForeignKey("ProductId").OnDelete(DeleteBehavior.Cascade).IsRequired();
        });

        modelBuilder.Entity("Souvlaki.Models.Payment", b =>
        {
            b.HasOne("Souvlaki.Models.Order", null).WithMany().HasForeignKey("OrderId").OnDelete(DeleteBehavior.Cascade).IsRequired();
            b.HasOne("Souvlaki.Models.PaymentMethod", null).WithMany().HasForeignKey("PaymentMethodId").OnDelete(DeleteBehavior.Cascade).IsRequired();
        });
    }
}
