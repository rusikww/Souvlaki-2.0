using Xunit;

namespace Souvlaki.Tests;

public class LoginTests
{
    [Theory]
    [InlineData("admin")]
    [InlineData("manager")]
    public void BlackBoxLogin(string role)
    {
        string key = "SOUVLAKI_" + role.ToUpperInvariant() + "_PASSWORD";
        string? old = Environment.GetEnvironmentVariable(key);
        string secret = Guid.NewGuid().ToString();
        try
        {
            Environment.SetEnvironmentVariable(key, secret);
            Assert.Equal(role, Access.Login(role, secret));
            Assert.Null(Access.Login(role, secret + "X"));
            Assert.Null(Access.Login("cashier", secret));
            Environment.SetEnvironmentVariable(key, null);
            Assert.Null(Access.Login(role, ""));
        }
        finally
        {
            Environment.SetEnvironmentVariable(key, old);
        }
    }
}
