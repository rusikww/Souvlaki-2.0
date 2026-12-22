namespace Souvlaki;

public static class Access
{
    public static string? Login(string login, string password)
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
