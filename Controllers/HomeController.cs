using Microsoft.AspNetCore.Mvc;
using Souvlaki.Models;

namespace Souvlaki.Controllers;

public class HomeController : Controller
{
    public IActionResult Index(string search = "", int categoryId = 0, string sort = "")
    {
        using SouvlakiContext db = ContextFactory.Open();
        MenuPage page = new MenuPage();
        page.Categories = db.Categories.ToList();
        page.Search = search;
        page.CategoryId = categoryId;
        page.Sort = sort;

        foreach (Product product in db.Products.ToList())
        {
            if (!product.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                continue;
            if (categoryId != 0 && product.CategoryId != categoryId)
                continue;
            page.Products.Add(product);
        }

        // Простая сортировка обменом элементов.
        for (int i = 0; i < page.Products.Count - 1; i++)
        {
            for (int j = 0; j < page.Products.Count - i - 1; j++)
            {
                Product first = page.Products[j];
                Product second = page.Products[j + 1];
                bool swap = false;
                if (sort == "cheap" && first.Price > second.Price)
                    swap = true;
                if (sort == "expensive" && first.Price < second.Price)
                    swap = true;
                if (sort == "name" && string.Compare(first.Name, second.Name) > 0)
                    swap = true;
                if (sort == "name-desc" && string.Compare(first.Name, second.Name) < 0)
                    swap = true;
                if (swap)
                {
                    page.Products[j] = second;
                    page.Products[j + 1] = first;
                }
            }
        }
        return View(page);
    }
}
