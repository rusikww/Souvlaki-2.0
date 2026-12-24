using Xunit;

namespace Souvlaki.Tests;

public class AccountTests
{
    [Fact]
    public void PasswordCheck()
    {
        string salt = PasswordHelper.CreateSalt();
        string hash = PasswordHelper.Hash("TestPassword123", salt);
        Assert.True(PasswordHelper.Matches("TestPassword123", salt, hash));
        Assert.False(PasswordHelper.Matches("WrongPassword", salt, hash));
    }

    [Fact]
    public void BlackBoxRegistrationInput()
    {
        Assert.True(Accounts.ValidLogin("ruslan123"));
        Assert.False(Accounts.ValidLogin("ab"));
        Assert.False(Accounts.ValidLogin("a b"));
        Assert.True(Accounts.ReservedLogin("admin"));
        Assert.True(Accounts.ReservedLogin("manager"));
        Assert.False(Accounts.ValidPassword("123"));
        Assert.True(Accounts.ValidPassword("Password123"));
        Assert.Equal("Пароли не совпадают.", Accounts.Register("newuser", "Password123", "Password321"));
        Assert.Equal("Этот логин занят.", Accounts.Register("ADMIN", "Password123", "Password123"));
    }
}
