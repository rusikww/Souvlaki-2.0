namespace Souvlaki;

public class EditForm : Form
{
    public TextBox NameInput { get; } = new TextBox { Width = 290 };
    public TextBox PhoneInput { get; } = new TextBox { Width = 290 };
    public NumericUpDown PriceInput { get; } = new NumericUpDown
    {
        Width = 290, DecimalPlaces = 2, Minimum = 0.01m, Maximum = 99999999m, Value = 1
    };
    public ComboBox CategoryInput { get; } = new ComboBox
    {
        Width = 290, DropDownStyle = ComboBoxStyle.DropDownList
    };

    private readonly bool phone;
    private readonly bool product;

    public EditForm(string title, bool phone = false, bool product = false)
    {
        this.phone = phone;
        this.product = product;
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        int height = 145;
        if (product)
            height = 270;
        else if (phone)
            height = 205;

        ClientSize = new Size(340, height);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        FlowLayoutPanel panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, Padding = new Padding(15)
        };

        NameInput.MaxLength = 100;
        PhoneInput.MaxLength = 30;
        panel.Controls.Add(new Label { Text = "Название / имя", AutoSize = true });
        panel.Controls.Add(NameInput);

        if (phone)
        {
            panel.Controls.Add(new Label { Text = "Телефон", AutoSize = true });
            panel.Controls.Add(PhoneInput);
        }

        if (product)
        {
            panel.Controls.Add(new Label { Text = "Цена", AutoSize = true });
            panel.Controls.Add(PriceInput);
            panel.Controls.Add(new Label { Text = "Категория", AutoSize = true });
            panel.Controls.Add(CategoryInput);
        }

        Button save = new Button { Text = "Сохранить", Width = 290, Height = 32 };
        save.Click += Save_Click;

        panel.Controls.Add(save);
        Controls.Add(panel);
        AcceptButton = save;
    }

    private bool ValidPhone(string text)
    {
        int start = 0;
        if (text.Length > 0 && text[0] == '+')
            start = 1;

        int count = text.Length - start;
        if (count < 7 || count > 15)
            return false;

        for (int i = start; i < text.Length; i++)
        {
            if (text[i] < '0' || text[i] > '9')
                return false;
        }

        return true;
    }

    private void Save_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameInput.Text) ||
            (phone && string.IsNullOrWhiteSpace(PhoneInput.Text)) ||
            (product && CategoryInput.SelectedItem == null))
        {
            MessageBox.Show("Заполните все поля.", "Проверьте ввод");
            return;
        }

        if (phone && !ValidPhone(PhoneInput.Text.Trim()))
        {
            MessageBox.Show("Введите от 7 до 15 цифр. В начале допустим знак +.", "Телефон");
            return;
        }

        if (MessageBox.Show("Сохранить данные?", "Подтверждение", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            DialogResult = DialogResult.OK;
    }
}
