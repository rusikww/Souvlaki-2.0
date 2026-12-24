using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Souvlaki.Models;

namespace Souvlaki.Controllers;

[Authorize(Roles = "admin")]
public class AdminController : Controller
{
    public IActionResult Index()
    {
        using SouvlakiContext db = ContextFactory.Open();
        AdminPage page = new AdminPage();
        page.Products = db.Products.ToList();
        page.Categories = db.Categories.ToList();
        page.Orders = db.Orders.ToList();
        page.OrderItems = db.OrderItems.ToList();
        page.Customers = db.Customers.ToList();
        page.Employees = db.Employees.ToList();
        page.Payments = db.Payments.ToList();
        page.PaymentMethods = db.PaymentMethods.ToList();
        return View(page);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Product(int id, string name, decimal price, int categoryId)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 100 || price <= 0 ||
            price > 99999999.99m || !ModelState.IsValid)
        {
            TempData["Message"] = "Проверьте название и цену.";
            return RedirectToAction("Index");
        }

        using SouvlakiContext db = ContextFactory.Open();
        if (db.Categories.Find(categoryId) == null)
            return BadRequest();

        Product product = new Product();
        if (id == 0)
            db.Products.Add(product);
        else
        {
            Product? found = db.Products.Find(id);
            if (found == null)
                return NotFound();
            product = found;
        }
        product.Name = name.Trim();
        product.Price = price;
        product.CategoryId = categoryId;
        db.SaveChanges();
        TempData["Message"] = "Блюдо сохранено.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Directory(string section, int id, string name, string phone = "")
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
        {
            TempData["Message"] = "Введите название или имя.";
            return RedirectToAction("Index");
        }
        using SouvlakiContext db = ContextFactory.Open();
        if (section == "customers")
        {
            int start = 0;
            if (phone.StartsWith("+"))
                start = 1;
            bool valid = phone.Length - start >= 7 && phone.Length - start <= 15;
            for (int i = start; i < phone.Length; i++)
            {
                if (phone[i] < '0' || phone[i] > '9')
                    valid = false;
            }
            if (!valid)
            {
                TempData["Message"] = "Введите телефон: от 7 до 15 цифр.";
                return RedirectToAction("Index");
            }

            Customer item = new Customer();
            if (id == 0)
                db.Customers.Add(item);
            else
            {
                Customer? found = db.Customers.Find(id);
                if (found == null)
                    return NotFound();
                item = found;
            }
            item.Name = name.Trim();
            item.Phone = phone;
        }
        else if (section == "employees")
        {
            Employee item = new Employee();
            if (id == 0)
                db.Employees.Add(item);
            else
            {
                Employee? found = db.Employees.Find(id);
                if (found == null)
                    return NotFound();
                item = found;
            }
            item.Name = name.Trim();
        }
        else if (section == "categories")
        {
            Category item = new Category();
            if (id == 0)
                db.Categories.Add(item);
            else
            {
                Category? found = db.Categories.Find(id);
                if (found == null)
                    return NotFound();
                item = found;
            }
            item.Name = name.Trim();
        }
        else if (section == "payments")
        {
            PaymentMethod item = new PaymentMethod();
            if (id == 0)
                db.PaymentMethods.Add(item);
            else
            {
                PaymentMethod? found = db.PaymentMethods.Find(id);
                if (found == null)
                    return NotFound();
                item = found;
            }
            item.Name = name.Trim();
        }
        else
            return BadRequest();

        db.SaveChanges();
        TempData["Message"] = "Данные сохранены.";
        return RedirectToAction("Index");
    }
}
