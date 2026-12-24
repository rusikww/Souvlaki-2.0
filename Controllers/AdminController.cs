using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Souvlaki.Models;

namespace Souvlaki.Controllers;

[Authorize(Roles = "admin")]
public class AdminController : Controller
{
    public IActionResult Orders(string? search)
    {
        using SouvlakiContext db = ContextFactory.Open();
        List<OrderRow> rows = new List<OrderRow>();
        List<OrderItem> items = db.OrderItems.ToList();
        List<Payment> payments = db.Payments.ToList();

        foreach (Order order in db.Orders.ToList())
        {
            OrderRow row = new OrderRow();
            row.Id = order.Id;
            row.Date = order.Date;
            row.Status = order.Status;
            row.Customer = db.Customers.Find(order.CustomerId)?.Name ?? "";
            row.Employee = db.Employees.Find(order.EmployeeId)?.Name ?? "";

            foreach (OrderItem item in items)
            {
                if (item.OrderId == order.Id)
                {
                    Product? product = db.Products.Find(item.ProductId);
                    if (row.Dishes != "") row.Dishes += ", ";
                    row.Dishes += product?.Name + " × " + item.Quantity;
                }
            }

            foreach (Payment payment in payments)
            {
                if (payment.OrderId == order.Id)
                {
                    row.Payment = db.PaymentMethods.Find(payment.PaymentMethodId)?.Name ?? "";
                    row.Total += payment.Amount;
                }
            }
            string text = row.Id + " " + row.Customer + " " + row.Dishes + " " + row.Status;
            if (text.Contains(search ?? "", StringComparison.OrdinalIgnoreCase))
                rows.Add(row);
        }
        rows.Reverse();
        return View(rows);
    }

    [HttpGet]
    public IActionResult EditOrder(int id)
    {
        using SouvlakiContext db = ContextFactory.Open();
        Order? order = db.Orders.Find(id);
        if (order == null) return NotFound();

        OrderPage page = new OrderPage();
        page.Id = order.Id;
        page.CustomerId = order.CustomerId;
        page.EmployeeId = order.EmployeeId;
        page.Status = order.Status;
        page.Customers = db.Customers.ToList();
        page.Employees = db.Employees.ToList();
        page.Methods = db.PaymentMethods.ToList();
        page.Products = db.Products.ToList();

        foreach (Payment payment in db.Payments.ToList())
            if (payment.OrderId == id)
                page.PaymentMethodId = payment.PaymentMethodId;
        foreach (OrderItem item in db.OrderItems.ToList())
            if (item.OrderId == id)
                page.Items.Add(item);
        return View(page);
    }

    [HttpPost]
    public IActionResult EditOrder(int id, int customerId, int employeeId,
        int methodId, string status, int[] productIds, int[] quantities, bool confirm)
    {
        using SouvlakiContext db = ContextFactory.Open();
        Order? order = db.Orders.Find(id);
        if (order == null) return NotFound();

        string[] statuses = { "Новый", "Готовится", "Готов", "Выдан", "Отменён" };
        if (!ModelState.IsValid || !confirm || !statuses.Contains(status) ||
            productIds.Length != quantities.Length ||
            db.Customers.Find(customerId) == null ||
            db.Employees.Find(employeeId) == null ||
            db.PaymentMethods.Find(methodId) == null)
            return OrderError(id, "Проверьте данные заказа и подтверждение.");

        List<OrderItem> oldItems = new List<OrderItem>();
        foreach (OrderItem item in db.OrderItems.ToList())
            if (item.OrderId == id) oldItems.Add(item);

        List<OrderItem> newItems = new List<OrderItem>();
        List<int> used = new List<int>();
        decimal sum = 0;
        for (int i = 0; i < productIds.Length; i++)
        {
            if (quantities[i] < 0 || quantities[i] > 100 || used.Contains(productIds[i]))
                return OrderError(id, "Недопустимые позиции заказа.");
            used.Add(productIds[i]);
            if (quantities[i] == 0) continue;

            Product? product = db.Products.Find(productIds[i]);
            if (product == null) return OrderError(id, "Блюдо не найдено.");
            OrderItem item = new OrderItem();
            item.OrderId = id;
            item.ProductId = product.Id;
            item.Price = product.Price;
            foreach (OrderItem old in oldItems)
                if (old.ProductId == product.Id) item.Price = old.Price;
            item.Quantity = quantities[i];
            newItems.Add(item);
            sum += item.Price * item.Quantity;
        }

        if (newItems.Count == 0 || sum <= 0 || sum > 99999999.99m)
            return OrderError(id, "Заказ пустой или сумма слишком большая.");

        Payment? savedPayment = null;
        foreach (Payment payment in db.Payments.ToList())
        {
            if (payment.OrderId == id)
            {
                if (savedPayment != null) return OrderError(id, "У заказа несколько оплат.");
                savedPayment = payment;
            }
        }
        if (savedPayment == null) return OrderError(id, "Оплата не найдена.");

        order.CustomerId = customerId;
        order.EmployeeId = employeeId;
        order.Status = status;
        savedPayment.PaymentMethodId = methodId;
        savedPayment.Amount = sum;
        db.OrderItems.RemoveRange(oldItems);
        db.OrderItems.AddRange(newItems);
        db.SaveChanges();
        TempData["Message"] = "Заказ сохранён.";
        return RedirectToAction("Orders");
    }

    private IActionResult OrderError(int id, string message)
    {
        TempData["Error"] = message;
        return RedirectToAction("EditOrder", new { id = id });
    }

    public IActionResult Directory(string section = "products", string? search = null)
    {
        using SouvlakiContext db = ContextFactory.Open();
        DirectoryPage page = new DirectoryPage();
        page.Section = section;
        page.Categories = db.Categories.ToList();
        if (section == "products")
        {
            page.Title = "Блюда";
            foreach (Product p in db.Products.ToList())
                page.Rows.Add(new DirectoryRow { Id = p.Id, Name = p.Name, Price = p.Price, CategoryId = p.CategoryId });
        }
        else if (section == "customers")
        {
            page.Title = "Клиенты";
            foreach (Customer c in db.Customers.ToList())
                page.Rows.Add(new DirectoryRow { Id = c.Id, Name = c.Name, Phone = c.Phone });
        }
        else if (section == "employees")
        {
            page.Title = "Сотрудники";
            foreach (Employee e in db.Employees.ToList())
                page.Rows.Add(new DirectoryRow { Id = e.Id, Name = e.Name });
        }
        else if (section == "categories")
        {
            page.Title = "Категории";
            foreach (Category c in page.Categories)
                page.Rows.Add(new DirectoryRow { Id = c.Id, Name = c.Name });
        }
        else if (section == "methods")
        {
            page.Title = "Способы оплаты";
            foreach (PaymentMethod m in db.PaymentMethods.ToList())
                page.Rows.Add(new DirectoryRow { Id = m.Id, Name = m.Name });
        }
        else return NotFound();

        page.Search = search ?? "";
        for (int i = page.Rows.Count - 1; i >= 0; i--)
        {
            string text = page.Rows[i].Name + " " + page.Rows[i].Phone;
            if (!text.Contains(page.Search, StringComparison.OrdinalIgnoreCase))
                page.Rows.RemoveAt(i);
        }
        return View(page);
    }

    [HttpPost]
    public IActionResult Save(string section, int id, string? name,
        string? phone, string? price, int categoryId, bool confirm)
    {
        name = (name ?? "").Trim();
        phone = (phone ?? "").Trim();
        if (!ModelState.IsValid || !confirm || name.Length == 0 || name.Length > 100)
            return DirectoryError(section, "Заполните название и подтвердите запись.");

        using SouvlakiContext db = ContextFactory.Open();
        if (section == "products")
        {
            decimal amount;
            if (!decimal.TryParse(price, System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.InvariantCulture, out amount) ||
                amount <= 0 || amount > 99999999m || db.Categories.Find(categoryId) == null)
                return DirectoryError(section, "Проверьте цену и категорию.");
            Product? item = new Product();
            if (id != 0) item = db.Products.Find(id);
            if (item == null) return NotFound();
            item.Name = name;
            item.Price = amount;
            item.CategoryId = categoryId;
            if (id == 0) db.Products.Add(item);
        }
        else if (section == "customers")
        {
            if (!ValidPhone(phone)) return DirectoryError(section, "Введите телефон: от 7 до 15 цифр.");
            Customer? item = new Customer();
            if (id != 0) item = db.Customers.Find(id);
            if (item == null) return NotFound();
            item.Name = name;
            item.Phone = phone;
            if (id == 0) db.Customers.Add(item);
        }
        else if (section == "employees")
        {
            Employee? item = new Employee();
            if (id != 0) item = db.Employees.Find(id);
            if (item == null) return NotFound();
            item.Name = name;
            if (id == 0) db.Employees.Add(item);
        }
        else if (section == "categories")
        {
            Category? item = new Category();
            if (id != 0) item = db.Categories.Find(id);
            if (item == null) return NotFound();
            item.Name = name;
            if (id == 0) db.Categories.Add(item);
        }
        else if (section == "methods")
        {
            PaymentMethod? item = new PaymentMethod();
            if (id != 0) item = db.PaymentMethods.Find(id);
            if (item == null) return NotFound();
            item.Name = name;
            if (id == 0) db.PaymentMethods.Add(item);
        }
        else return NotFound();

        db.SaveChanges();
        TempData["Message"] = "Данные сохранены.";
        return RedirectToAction("Directory", new { section = section });
    }

    private bool ValidPhone(string phone)
    {
        int start = 0;
        if (phone.Length > 0 && phone[0] == '+') start = 1;
        if (phone.Length - start < 7 || phone.Length - start > 15) return false;
        for (int i = start; i < phone.Length; i++)
            if (phone[i] < '0' || phone[i] > '9') return false;
        return true;
    }

    private IActionResult DirectoryError(string section, string message)
    {
        TempData["Error"] = message;
        return RedirectToAction("Directory", new { section = section });
    }
}
