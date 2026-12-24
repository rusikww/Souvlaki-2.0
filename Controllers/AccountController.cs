using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Souvlaki.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
        {
            ViewBag.Error = "Введите логин и пароль.";
            return View();
        }

        string? role = Accounts.Login(login, password);
        if (role == null)
        {
            ViewBag.Error = "Неверный логин или пароль.";
            return View();
        }

        List<Claim> claims = new List<Claim>();
        claims.Add(new Claim(ClaimTypes.Name, login.Trim().ToLowerInvariant()));
        claims.Add(new Claim(ClaimTypes.Role, role));
        ClaimsIdentity identity = new ClaimsIdentity(claims,
            CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Clear();
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(string login, string password, string repeat)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
        {
            ViewBag.Error = "Заполните все поля.";
            return View();
        }

        try
        {
            string error = Accounts.Register(login, password, repeat);
            if (error != "")
            {
                ViewBag.Error = error;
                return View();
            }
        }
        catch (Exception)
        {
            ViewBag.Error = "Не удалось зарегистрировать пользователя.";
            return View();
        }

        TempData["Message"] = "Аккаунт создан. Войдите в систему.";
        return RedirectToAction("Login");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
