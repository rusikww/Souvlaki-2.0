using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage;
using Souvlaki.Models;
using System.Text.Json;

namespace Souvlaki.Controllers;

[Authorize]
public class CartController : Controller
{
    private Cart GetCart()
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

    private int GetOrderId()
    {
        int? id = HttpContext.Session.GetInt32("OrderId");
        if (id == null)
            return 0;
        return id.Value;
    }

    public IActionResult Index()
    {
        using SouvlakiContext db = ContextFactory.Open();
        OrderPage page = new OrderPage();
        page.Cart = GetCart();
        page.Products = db.Products.ToList();
        page.Customers = db.Customers.ToList();
        page.Employees = db.Employees.ToList();
        page.PaymentMethods = db.PaymentMethods.ToList();
        page.OrderId = GetOrderId();
        if (page.OrderId != 0)
        {
            if (!User.IsInRole("admin"))
                return Forbid();
            Order? order = db.Orders.Find(page.OrderId);
            if (order == null)
                return NotFound();
            page.CustomerId = order.CustomerId;
            page.EmployeeId = order.EmployeeId;
            page.Status = order.Status;
            foreach (Payment payment in db.Payments.ToList())
            {
                if (payment.OrderId == order.Id)
                    page.PaymentMethodId = payment.PaymentMethodId;
            }
        }
        return View(page);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(int id, bool fromCart = false)
    {
        using SouvlakiContext db = ContextFactory.Open();
        Product? product = db.Products.Find(id);
        if (product == null)
            return NotFound();

        Cart cart = GetCart();
        if (!cart.Add(product))
            TempData["Message"] = "Максимум 100 штук одного блюда.";
        else
            TempData["Message"] = "Блюдо добавлено в корзину.";
        SaveCart(cart);
        if (fromCart)
            return RedirectToAction("Index");
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Quantity(int index, int change)
    {
        Cart cart = GetCart();
        if (index >= 0 && index < cart.Items.Count && (change == 1 || change == -1))
        {
            OrderItem item = cart.Items[index];
            if (!cart.SetQuantity(item, item.Quantity + change))
                TempData["Message"] = "Количество должно быть от 1 до 100.";
            SaveCart(cart);
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int index)
    {
        Cart cart = GetCart();
        cart.RemoveAt(index);
        SaveCart(cart);
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        HttpContext.Session.Remove("Cart");
        HttpContext.Session.Remove("OrderId");
        return RedirectToAction("Index");
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id)
    {
        using SouvlakiContext db = ContextFactory.Open();
        if (db.Orders.Find(id) == null)
            return NotFound();
        Cart cart = new Cart();
        foreach (OrderItem item in db.OrderItems.ToList())
        {
            if (item.OrderId == id)
                cart.Items.Add(item);
        }
        SaveCart(cart);
        HttpContext.Session.SetInt32("OrderId", id);
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Checkout(int customerId, int employeeId, int paymentMethodId,
        string status = "Новый")
    {
        Cart cart = GetCart();
        int orderId = GetOrderId();
        bool admin = User.IsInRole("admin");
        if (orderId != 0 && !admin)
            return Forbid();
        if (!admin)
            status = "Новый";

        string[] statuses = { "Новый", "Готовится", "Готов", "Выдан", "Отменён" };
        if (Array.IndexOf(statuses, status) == -1 || cart.Items.Count == 0 ||
            cart.Total() > 99999999.99m)
        {
            TempData["Message"] = "Проверьте состав заказа и сумму.";
            return RedirectToAction("Index");
        }

        try
        {
            using SouvlakiContext db = ContextFactory.Open();
            if (db.Customers.Find(customerId) == null || db.Employees.Find(employeeId) == null ||
                db.PaymentMethods.Find(paymentMethodId) == null)
            {
                TempData["Message"] = "Выберите клиента, сотрудника и оплату.";
                return RedirectToAction("Index");
            }

            using IDbContextTransaction transaction = db.Database.BeginTransaction();
            Order order;
            Payment payment = new Payment();

            if (orderId == 0)
            {
                order = new Order();
                order.Date = DateTime.Now;
                db.Orders.Add(order);
            }
            else
            {
                Order? found = db.Orders.Find(orderId);
                if (found == null)
                    return NotFound();
                order = found;
                foreach (Payment old in db.Payments.ToList())
                {
                    if (old.OrderId == orderId)
                        db.Payments.Remove(old);
                }
                foreach (OrderItem old in db.OrderItems.ToList())
                {
                    if (old.OrderId == orderId)
                        db.OrderItems.Remove(old);
                }
            }

            order.CustomerId = customerId;
            order.EmployeeId = employeeId;
            order.Status = status;
            db.SaveChanges();

            foreach (OrderItem item in cart.Items)
            {
                OrderItem line = new OrderItem();
                line.OrderId = order.Id;
                line.ProductId = item.ProductId;
                line.Quantity = item.Quantity;
                line.Price = item.Price;
                db.OrderItems.Add(line);
            }

            payment.OrderId = order.Id;
            payment.PaymentMethodId = paymentMethodId;
            payment.Amount = cart.Total();
            db.Payments.Add(payment);
            db.SaveChanges();
            transaction.Commit();

            HttpContext.Session.Remove("Cart");
            HttpContext.Session.Remove("OrderId");
            TempData["Message"] = "Заказ №" + order.Id + " сохранён.";
            if (admin && orderId != 0)
                return RedirectToAction("Index", "Admin");
            return RedirectToAction("Index", "Home");
        }
        catch (Exception)
        {
            TempData["Message"] = "Не удалось сохранить заказ. Проверьте данные.";
            return RedirectToAction("Index");
        }
    }
}
