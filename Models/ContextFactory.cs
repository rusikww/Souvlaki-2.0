using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Souvlaki.Models;

public class ContextFactory : IDesignTimeDbContextFactory<SouvlakiContext>
{
    public SouvlakiContext CreateDbContext(string[] args)
    {
        return Open();
    }

    public static SouvlakiContext Open()
    {
        DbContextOptionsBuilder<SouvlakiContext> options = new DbContextOptionsBuilder<SouvlakiContext>();
        options.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=Souvlaki;Trusted_Connection=True;TrustServerCertificate=True");
        return new SouvlakiContext(options.Options);
    }
}
