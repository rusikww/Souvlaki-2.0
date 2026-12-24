using Souvlaki.Models;

namespace Souvlaki;

public static class Accounts
{
    public static bool ValidLogin(string login)
    {
        if (login.Length < 3 || login.Length > 40)
            return false;

        foreach (char symbol in login)
        {
            if (!(symbol >= 'a' && symbol <= 'z') &&
                !(symbol >= '0' && symbol <= '9') && symbol != '_')
                return false;
        }
        return true;
    }

    public static bool ReservedLogin(string login)
    {
        return login == "admin" || login == "manager";
    }

    public static bool ValidPassword(string password)
    {
        return password.Length >= 8 && password.Length <= 128 &&
            !string.IsNullOrWhiteSpace(password);
    }

    public static string Register(string login, string password, string repeat)
    {
        login = login.Trim().ToLowerInvariant();
        if (!ValidLogin(login))
            return "Логин: от 3 до 40 латинских букв, цифр или знаков _.";
        if (ReservedLogin(login))
            return "Этот логин занят.";
        if (!ValidPassword(password))
            return "Пароль должен содержать от 8 до 128 символов.";
        if (password != repeat)
            return "Пароли не совпадают.";

        using SouvlakiContext db = ContextFactory.Open();
        if (db.Users.Find(login) != null)
            return "Этот логин уже зарегистрирован.";

        UserAccount user = new UserAccount();
        user.Login = login;
        user.Salt = PasswordHelper.CreateSalt();
        user.PasswordHash = PasswordHelper.Hash(password, user.Salt);
        db.Users.Add(user);
        db.SaveChanges();
        return "";
    }

    public static string? Login(string login, string password)
    {
        login = login.Trim().ToLowerInvariant();
        if (ReservedLogin(login))
            return BuiltInLogin(login, password);

        if (!ValidLogin(login) || !ValidPassword(password))
            return null;

        using SouvlakiContext db = ContextFactory.Open();
        UserAccount? user = db.Users.Find(login);
        if (user == null)
            return null;

        if (PasswordHelper.Matches(password, user.Salt, user.PasswordHash))
            return "manager";

        return null;
    }

    public static string? BuiltInLogin(string login, string password)
    {
        string? expected;
        if (login == "admin")
            expected = Environment.GetEnvironmentVariable("SOUVLAKI_ADMIN_PASSWORD");
        else if (login == "manager")
            expected = Environment.GetEnvironmentVariable("SOUVLAKI_MANAGER_PASSWORD");
        else
            return null;

        if (string.IsNullOrEmpty(expected) || expected.Length < 8 || password != expected)
            return null;

        return login;
    }
}
