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
    public async Task<IActionResult> Login(string? login, string? password)
    {
        string name = (login ?? "").Trim().ToLowerInvariant();
        string? role = Accounts.Login(name, password ?? "");
        if (role == null)
        {
            ViewBag.Error = "Неверный логин или пароль.";
            return View();
        }

        List<Claim> claims = new List<Claim>();
        claims.Add(new Claim(ClaimTypes.Name, name));
        claims.Add(new Claim(ClaimTypes.Role, role));
        ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Clear();
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(string? login, string? password, string? repeat)
    {
        string error;
        try
        {
            error = Accounts.Register(login ?? "", password ?? "", repeat ?? "");
        }
        catch (Exception)
        {
            error = "Не удалось создать аккаунт. Проверьте логин и подключение к базе.";
        }

        if (error != "")
        {
            ViewBag.Error = error;
            return View();
        }

        TempData["Message"] = "Аккаунт создан. Войдите в систему.";
        return RedirectToAction("Login");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }
}
