namespace Souvlaki;

public class RegisterForm : Form
{
    private readonly TextBox login = new TextBox { Left = 25, Top = 45, Width = 270, MaxLength = 40 };
    private readonly TextBox password = new TextBox { Left = 25, Top = 105, Width = 270, UseSystemPasswordChar = true, MaxLength = 128 };
    private readonly TextBox repeat = new TextBox { Left = 25, Top = 165, Width = 270, UseSystemPasswordChar = true, MaxLength = 128 };

    public string UserLogin { get; private set; } = "";

    public RegisterForm()
    {
        Text = "Регистрация";
        ClientSize = new Size(320, 270);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Controls.Add(new Label { Left = 25, Top = 22, Text = "Логин (латиница)", AutoSize = true });
        Controls.Add(login);
        Controls.Add(new Label { Left = 25, Top = 82, Text = "Пароль (от 8 символов)", AutoSize = true });
        Controls.Add(password);
        Controls.Add(new Label { Left = 25, Top = 142, Text = "Повторите пароль", AutoSize = true });
        Controls.Add(repeat);

        Button register = new Button { Left = 25, Top = 215, Width = 270, Height = 32, Text = "Зарегистрироваться" };
        register.Click += Register_Click;
        Controls.Add(register);
        AcceptButton = register;
    }

    private void Register_Click(object? sender, EventArgs e)
    {
        try
        {
            string error = Accounts.Register(login.Text, password.Text, repeat.Text);
            if (error != "")
            {
                MessageBox.Show(error, "Регистрация");
                return;
            }

            UserLogin = login.Text.Trim().ToLowerInvariant();
            MessageBox.Show("Регистрация прошла успешно. Теперь войдите в аккаунт.", "Регистрация");
            DialogResult = DialogResult.OK;
        }
        catch (Exception)
        {
            MessageBox.Show("Не удалось зарегистрировать пользователя. Проверьте базу данных и логин.", "Ошибка");
        }
    }
}
