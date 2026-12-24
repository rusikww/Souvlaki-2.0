namespace Souvlaki.Models;

public class UserAccount
{
    public string Login { get; set; } = "";
    public string Salt { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}
