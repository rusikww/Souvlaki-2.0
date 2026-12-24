using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Souvlaki.Models;
using System.Text.Json;

namespace Souvlaki.Controllers;

public class HomeController : Controller
{
    public IActionResult Index(string? search, int category = 0, string sort = "")
    {
        using SouvlakiContext db = ContextFactory.Open();
        MenuPage page = new MenuPage();
        page.Categories = db.Categories.ToList();
        page.Search = "";
        if (search != null)
            page.Search = search;
        page.CategoryId = category;
        page.Sort = sort;

        foreach (Product product in db.Products.ToList())
        {
            Category? group = db.Categories.Find(product.CategoryId);
            bool matches = product.Name.Contains(page.Search, StringComparison.OrdinalIgnoreCase);
            if (group != null && group.Name.Contains(page.Search, StringComparison.OrdinalIgnoreCase))
                matches = true;
            if (matches && (category == 0 || category == product.CategoryId))
                page.Products.Add(product);
        }

        // Простая сортировка небольшого меню.
        for (int i = 0; i < page.Products.Count; i++)
        {
            for (int j = 0; j < page.Products.Count - i - 1; j++)
            {
                Product first = page.Products[j];
                Product second = page.Products[j + 1];
                bool swap = first.Id > second.Id;
                if (sort == "price") swap = first.Price > second.Price;
                else if (sort == "price_desc") swap = first.Price < second.Price;
                else if (sort == "name") swap = string.Compare(first.Name, second.Name) > 0;
                else if (sort == "name_desc") swap = string.Compare(first.Name, second.Name) < 0;
                if (swap)
                {
                    page.Products[j] = second;
                    page.Products[j + 1] = first;
                }
            }
        }
        return View(page);
    }

    private Cart ReadCart()
    {
        Cart cart = new Cart();
        string? json = HttpContext.Session.GetString("Cart");
        if (json != null)
        {
            List<OrderItem>? items = JsonSerializer.Deserialize<List<OrderItem>>(json);
            if (items != null)
                cart.Items.AddRange(items);
        }
        return cart;
    }

    private void SaveCart(Cart cart)
    {
        HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart.Items));
    }

    [Authorize, HttpPost]
    public IActionResult Add(int id)
    {
        using SouvlakiContext db = ContextFactory.Open();
        Product? product = db.Products.Find(id);
        if (product != null)
        {
            Cart cart = ReadCart();
            if (cart.Add(product))
            {
                SaveCart(cart);
                TempData["Message"] = "Блюдо добавлено в корзину.";
            }
            else
                TempData["Error"] = "Максимум 100 штук одного блюда.";
        }
        return RedirectToAction("Index");
    }

    [Authorize]
    public IActionResult Basket()
    {
        using SouvlakiContext db = ContextFactory.Open();
        OrderPage page = new OrderPage();
        page.Items = ReadCart().Items;
        foreach (PaymentMethod method in db.PaymentMethods.ToList())
        {
            if (IsOnlinePayment(method))
                page.Methods.Add(method);
        }
        page.Products = db.Products.ToList();
        return View(page);
    }

    [Authorize, HttpPost]
    public IActionResult Quantity(int id, int quantity)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Введите правильное количество.";
            return RedirectToAction("Basket");
        }
        Cart cart = ReadCart();
        for (int i = 0; i < cart.Items.Count; i++)
        {
            if (cart.Items[i].ProductId == id)
            {
                if (quantity == 0)
                    cart.RemoveAt(i);
                else if (!cart.SetQuantity(cart.Items[i], quantity))
                    TempData["Error"] = "Количество должно быть от 1 до 100.";
                break;
            }
        }
        SaveCart(cart);
        return RedirectToAction("Basket");
    }

    private bool IsOnlinePayment(PaymentMethod method)
    {
        return method.Name == "Карта" || method.Name == "СБП";
    }

    private int CustomerId(SouvlakiContext db)
    {
        string name = "Аккаунт: " + User.Identity!.Name;
        foreach (Customer customer in db.Customers.ToList())
        {
            if (customer.Name == name && customer.Phone == "")
                return customer.Id;
        }

        Customer newCustomer = new Customer();
        newCustomer.Name = name;
        db.Customers.Add(newCustomer);
        db.SaveChanges();
        return newCustomer.Id;
    }

    private int EmployeeId(SouvlakiContext db)
    {
        foreach (Employee employee in db.Employees.ToList())
        {
            if (employee.Name == "Онлайн-заказы")
                return employee.Id;
        }

        Employee newEmployee = new Employee();
        newEmployee.Name = "Онлайн-заказы";
        db.Employees.Add(newEmployee);
        db.SaveChanges();
        return newEmployee.Id;
    }

    [Authorize, HttpPost]
    public IActionResult Checkout(int methodId, bool confirm)
    {
        Cart cart = ReadCart();
        using SouvlakiContext db = ContextFactory.Open();
        PaymentMethod? method = db.PaymentMethods.Find(methodId);
        if (!ModelState.IsValid || !confirm || cart.Items.Count == 0 ||
            method == null || !IsOnlinePayment(method))
        {
            TempData["Error"] = "Выберите карту или СБП и подтвердите заказ.";
            return RedirectToAction("Basket");
        }

        foreach (OrderItem item in cart.Items)
        {
            if (db.Products.Find(item.ProductId) == null)
            {
                TempData["Error"] = "Одно из блюд больше недоступно.";
                return RedirectToAction("Basket");
            }
        }
        decimal total = cart.Total();
        if (total <= 0 || total > 99999999.99m)
        {
            TempData["Error"] = "Недопустимая сумма заказа.";
            return RedirectToAction("Basket");
        }

        using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction = db.Database.BeginTransaction();
        Order order = new Order();
        order.Date = DateTime.Now;
        order.CustomerId = CustomerId(db);
        order.EmployeeId = EmployeeId(db);
        order.Status = "Новый";
        db.Orders.Add(order);
        db.SaveChanges();

        foreach (OrderItem item in cart.Items)
        {
            item.OrderId = order.Id;
            db.OrderItems.Add(item);
        }

        Payment payment = new Payment();
        payment.OrderId = order.Id;
        payment.PaymentMethodId = methodId;
        payment.Amount = total;
        db.Payments.Add(payment);
        db.SaveChanges();
        transaction.Commit();
        HttpContext.Session.Remove("Cart");
        TempData["Message"] = "Заказ № " + order.Id + " оформлен.";
        return RedirectToAction("Index");
    }

    public IActionResult Error()
    {
        return View();
    }
}
