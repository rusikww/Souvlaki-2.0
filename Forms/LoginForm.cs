namespace Souvlaki;

public class LoginForm : Form
{
    private readonly TextBox login = new TextBox { Left = 25, Top = 45, Width = 270 };
    private readonly TextBox password = new TextBox { Left = 25, Top = 105, Width = 270, UseSystemPasswordChar = true };

    public bool IsAdmin { get; private set; }

    public LoginForm()
    {
        Text = "Вход в сувлачную";
        ClientSize = new Size(320, 220);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Button button = new Button { Left = 25, Top = 155, Width = 270, Height = 32, Text = "Войти" };

        Controls.Add(new Label { Left = 25, Top = 22, Text = "Логин", AutoSize = true });
        Controls.Add(login);
        Controls.Add(new Label { Left = 25, Top = 82, Text = "Пароль", AutoSize = true });
        Controls.Add(password);
        Controls.Add(button);
        AcceptButton = button;

        button.Click += Login_Click;
    }

    private void Login_Click(object? sender, EventArgs e)
    {
        string? role = Access.Login(login.Text, password.Text);
        if (role == null)
        {
            MessageBox.Show("Неверный логин или пароль.", "Вход");
            password.Clear();
            password.Focus();
            return;
        }

        IsAdmin = role == "admin";
        DialogResult = DialogResult.OK;
    }
}
