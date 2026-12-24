using Microsoft.EntityFrameworkCore;
using Souvlaki.Models;

namespace Souvlaki;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            using (SouvlakiContext db = ContextFactory.Open())
            {
                db.Database.Migrate();
            }

            using LoginForm login = new LoginForm();
            if (login.ShowDialog() != DialogResult.OK)
                return;

            Application.Run(new MainForm(login.IsAdmin));
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
