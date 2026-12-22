using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Souvlaki.Models;

namespace Souvlaki.Migrations;

[DbContext(typeof(SouvlakiContext))]
[Migration("20261217000200_ImportOrders")]
public class ImportOrders : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Customers",
            columns: new[] { "Id", "Name", "Phone" },
            values: new object[,]
            {
                { 1, "Иван", "9000000001" },
                { 2, "Олег", "9000000002" },
                { 3, "Анна", "9000000003" },
                { 4, "Дмитрий", "9000000004" }
            });

        migrationBuilder.InsertData(
            table: "Employees",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1, "Артур" },
                { 2, "Максим" }
            });

        migrationBuilder.InsertData(
            table: "Categories",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1, "еда" },
                { 2, "напитки" }
            });

        migrationBuilder.InsertData(
            table: "PaymentMethods",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1, "Карта" },
                { 2, "Наличные" },
                { 3, "СБП" }
            });

        migrationBuilder.InsertData(
            table: "Products",
            columns: new[] { "Id", "Name", "Price", "CategoryId" },
            values: new object[,]
            {
                { 1, "Сувлаки", 350m, 1 },
                { 2, "Кола", 100m, 2 },
                { 3, "Гирос", 300m, 1 },
                { 4, "Чай", 50m, 2 },
                { 5, "Картофель фри", 150m, 1 },
                { 6, "Сок", 120m, 2 }
            });

        migrationBuilder.InsertData(
            table: "Orders",
            columns: new[] { "Id", "Date", "CustomerId", "EmployeeId" },
            values: new object[,]
            {
                { 1, new DateTime(2026, 12, 17), 1, 1 },
                { 2, new DateTime(2026, 12, 17), 2, 2 },
                { 3, new DateTime(2026, 12, 17), 1, 1 },
                { 4, new DateTime(2026, 12, 17), 3, 2 },
                { 5, new DateTime(2026, 12, 17), 4, 1 },
                { 6, new DateTime(2026, 12, 17), 2, 2 },
                { 7, new DateTime(2026, 12, 17), 3, 1 },
                { 8, new DateTime(2026, 12, 17), 4, 2 }
            });

        migrationBuilder.InsertData(
            table: "OrderItems",
            columns: new[] { "Id", "OrderId", "ProductId", "Quantity", "Price" },
            values: new object[,]
            {
                { 1, 1, 1, 1, 350m },
                { 2, 1, 2, 1, 100m },
                { 3, 2, 3, 1, 300m },
                { 4, 2, 4, 1, 50m },
                { 5, 3, 1, 2, 350m },
                { 6, 4, 5, 1, 150m },
                { 7, 4, 2, 1, 100m },
                { 8, 5, 3, 2, 300m },
                { 9, 6, 1, 1, 350m },
                { 10, 6, 6, 1, 120m },
                { 11, 7, 4, 2, 50m },
                { 12, 8, 3, 1, 300m },
                { 13, 8, 2, 2, 100m }
            });

        migrationBuilder.InsertData(
            table: "Payments",
            columns: new[] { "Id", "OrderId", "PaymentMethodId", "Amount" },
            values: new object[,]
            {
                { 1, 1, 1, 450m },
                { 2, 2, 2, 350m },
                { 3, 3, 1, 700m },
                { 4, 4, 1, 250m },
                { 5, 5, 2, 600m },
                { 6, 6, 3, 470m },
                { 7, 7, 2, 100m },
                { 8, 8, 3, 500m }
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData("Payments", "Id", 8);
        migrationBuilder.DeleteData("Payments", "Id", 7);
        migrationBuilder.DeleteData("Payments", "Id", 6);
        migrationBuilder.DeleteData("Payments", "Id", 5);
        migrationBuilder.DeleteData("Payments", "Id", 4);
        migrationBuilder.DeleteData("Payments", "Id", 3);
        migrationBuilder.DeleteData("Payments", "Id", 2);
        migrationBuilder.DeleteData("Payments", "Id", 1);
        migrationBuilder.DeleteData("OrderItems", "Id", 13);
        migrationBuilder.DeleteData("OrderItems", "Id", 12);
        migrationBuilder.DeleteData("OrderItems", "Id", 11);
        migrationBuilder.DeleteData("OrderItems", "Id", 10);
        migrationBuilder.DeleteData("OrderItems", "Id", 9);
        migrationBuilder.DeleteData("OrderItems", "Id", 8);
        migrationBuilder.DeleteData("OrderItems", "Id", 7);
        migrationBuilder.DeleteData("OrderItems", "Id", 6);
        migrationBuilder.DeleteData("OrderItems", "Id", 5);
        migrationBuilder.DeleteData("OrderItems", "Id", 4);
        migrationBuilder.DeleteData("OrderItems", "Id", 3);
        migrationBuilder.DeleteData("OrderItems", "Id", 2);
        migrationBuilder.DeleteData("OrderItems", "Id", 1);
        migrationBuilder.DeleteData("Orders", "Id", 8);
        migrationBuilder.DeleteData("Orders", "Id", 7);
        migrationBuilder.DeleteData("Orders", "Id", 6);
        migrationBuilder.DeleteData("Orders", "Id", 5);
        migrationBuilder.DeleteData("Orders", "Id", 4);
        migrationBuilder.DeleteData("Orders", "Id", 3);
        migrationBuilder.DeleteData("Orders", "Id", 2);
        migrationBuilder.DeleteData("Orders", "Id", 1);
        migrationBuilder.DeleteData("Products", "Id", 6);
        migrationBuilder.DeleteData("Products", "Id", 5);
        migrationBuilder.DeleteData("Products", "Id", 4);
        migrationBuilder.DeleteData("Products", "Id", 3);
        migrationBuilder.DeleteData("Products", "Id", 2);
        migrationBuilder.DeleteData("Products", "Id", 1);
        migrationBuilder.DeleteData("PaymentMethods", "Id", 3);
        migrationBuilder.DeleteData("PaymentMethods", "Id", 2);
        migrationBuilder.DeleteData("PaymentMethods", "Id", 1);
        migrationBuilder.DeleteData("Categories", "Id", 2);
        migrationBuilder.DeleteData("Categories", "Id", 1);
        migrationBuilder.DeleteData("Employees", "Id", 2);
        migrationBuilder.DeleteData("Employees", "Id", 1);
        migrationBuilder.DeleteData("Customers", "Id", 4);
        migrationBuilder.DeleteData("Customers", "Id", 3);
        migrationBuilder.DeleteData("Customers", "Id", 2);
        migrationBuilder.DeleteData("Customers", "Id", 1);
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        InitialSchema.BuildSchema(modelBuilder);
    }
}
