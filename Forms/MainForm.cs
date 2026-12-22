using Souvlaki.Models;

namespace Souvlaki;

public class MainForm : Form
{
    private readonly bool isAdmin;
    private readonly DataGridView grid = new DataGridView
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    private readonly TextBox search = new TextBox { Width = 220 };
    private readonly ComboBox categoryFilter = new ComboBox
    {
        Width = 150,
        DropDownStyle = ComboBoxStyle.DropDownList
    };
    private readonly ComboBox sortFilter = new ComboBox
    {
        Width = 175,
        DropDownStyle = ComboBoxStyle.DropDownList
    };
    private bool loadingFilters;
    private readonly Button add = new Button { Text = "Добавить", AutoSize = true };
    private readonly Button edit = new Button { Text = "Изменить", AutoSize = true };
    private readonly Cart cart = new Cart();
    private readonly Button basket = new Button { Text = "Корзина", AutoSize = true };
    private string section = "Меню";

    public MainForm(bool isAdmin)
    {
        this.isAdmin = isAdmin;
        if (isAdmin)
            Text = "Сувлачная — Администратор";
        else
            Text = "Сувлачная — Менеджер";
        ClientSize = new Size(1000, 620);
        MinimumSize = new Size(940, 420);
        StartPosition = FormStartPosition.CenterScreen;

        FlowLayoutPanel menu = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(5) };
        string[] names;
        if (isAdmin)
            names = new[] { "Меню", "Заказы", "Клиенты", "Блюда", "Сотрудники", "Категории", "Способы оплаты" };
        else
            names = new[] { "Меню" };

        foreach (string name in names)
        {
            Button button = new Button { Text = name, AutoSize = true, Height = 30 };
            button.Click += Menu_Click;
            menu.Controls.Add(button);
        }

        FlowLayoutPanel toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(5) };
        toolbar.Controls.Add(new Label { Text = "Поиск:", AutoSize = true, Padding = new Padding(0, 5, 0, 0) });
        toolbar.Controls.Add(search);
        toolbar.Controls.Add(categoryFilter);
        toolbar.Controls.Add(sortFilter);
        toolbar.Controls.Add(add);
        toolbar.Controls.Add(edit);
        toolbar.Controls.Add(basket);
        basket.Click += Basket_Click;

        Controls.Add(grid);
        Controls.Add(toolbar);
        Controls.Add(menu);

        sortFilter.Items.Add("По ID");
        sortFilter.Items.Add("Название А-Я");
        sortFilter.Items.Add("Название Я-А");
        sortFilter.Items.Add("Цена по возрастанию");
        sortFilter.Items.Add("Цена по убыванию");
        sortFilter.SelectedIndex = 0;

        search.TextChanged += Search_TextChanged;
        categoryFilter.SelectedIndexChanged += CategoryFilter_Changed;
        sortFilter.SelectedIndexChanged += CategoryFilter_Changed;
        add.Click += Add_Click;
        edit.Click += Edit_Click;
        Shown += MainForm_Shown;
    }

    private void MainForm_Shown(object? sender, EventArgs e)
    {
        OpenSection("Меню");
    }

    private void LoadCategories()
    {
        using SouvlakiContext db = new ContextFactory()
            .CreateDbContext(Array.Empty<string>());

        List<Category> categories = new List<Category>();
        categories.Add(new Category { Id = 0, Name = "Все категории" });

        foreach (Category category in db.Categories.ToList())
        {
            categories.Add(category);
        }

        categoryFilter.DisplayMember = "Name";
        categoryFilter.ValueMember = "Id";
        categoryFilter.DataSource = categories;
        categoryFilter.SelectedIndex = 0;
    }

    private void Menu_Click(object? sender, EventArgs e)
    {
        if (sender is Button button)
            OpenSection(button.Text);
    }

    private void Search_TextChanged(object? sender, EventArgs e)
    {
        if (!loadingFilters)
            ReloadSafe();
    }

    private void CategoryFilter_Changed(object? sender, EventArgs e)
    {
        if (!loadingFilters)
            ReloadSafe();
    }

    private void Add_Click(object? sender, EventArgs e)
    {
        if (section != "Меню")
        {
            EditSafe(0);
            return;
        }

        if (grid.CurrentRow == null)
        {
            MessageBox.Show("Сначала выберите блюдо.", "Меню");
            return;
        }

        Product product = new Product
        {
            Id = Convert.ToInt32(grid.CurrentRow.Cells[0].Value),
            Price = Convert.ToDecimal(grid.CurrentRow.Cells[3].Value)
        };
        if (!cart.Add(product))
            MessageBox.Show("Максимум 100 штук одного блюда.", "Количество");
        UpdateBasket();
    }

    private void UpdateBasket()
    {
        basket.Text = $"Корзина ({cart.Items.Count})";
    }

    private void Basket_Click(object? sender, EventArgs e)
    {
        try
        {
            using var db = new ContextFactory().CreateDbContext(Array.Empty<string>());
            using OrderForm form = new OrderForm(db, cart, 0, isAdmin);
            DialogResult result = form.ShowDialog(this);
            UpdateBasket();
            if (result == DialogResult.OK)
                MessageBox.Show("Заказ сохранён.", "Заказ");
        }
        catch (Exception)
        {
            MessageBox.Show("Не удалось открыть корзину. Проверьте подключение к базе.", "Ошибка");
        }
    }

    private void Edit_Click(object? sender, EventArgs e)
    {
        if (grid.CurrentRow == null)
        {
            MessageBox.Show("Выберите строку для изменения.", "Изменение");
            return;
        }
        else
        {
            int id = Convert.ToInt32(grid.CurrentRow.Cells[0].Value);
            EditSafe(id);
        }
    }

    private void OpenSection(string name)
    {
        if (!isAdmin && name != "Меню") return;
        section = name;
        add.Text = name == "Меню" ? "В корзину" : "Добавить";
        basket.Visible = name == "Меню";
        UpdateBasket();
        edit.Visible = isAdmin && name != "Меню";

        bool showFilters = name == "Меню" || name == "Блюда";
        categoryFilter.Visible = showFilters;
        sortFilter.Visible = showFilters;

        loadingFilters = true;
        try
        {
            search.Clear();
            if (showFilters)
            {
                LoadCategories();
                sortFilter.SelectedIndex = 0;
            }
        }
        catch (Exception ex)
        {
            grid.Rows.Clear();
            MessageBox.Show(ex.Message, "Ошибка");
            return;
        }
        finally
        {
            loadingFilters = false;
        }

        ReloadSafe();
    }

    private void ReloadSafe()
    {
        try
        {
            Reload();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    private void EditSafe(int id)
    {
        try
        {
            EditRecord(id);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    private bool Matches(params string[] values)
    {
        foreach (string value in values)
        {
            if (value.Contains(search.Text, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private void Columns(params string[] names)
    {
        grid.Rows.Clear();
        grid.Columns.Clear();
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        foreach (string name in names)
            grid.Columns.Add(name, name);
    }

    private void Reload()
    {
        using SouvlakiContext db = new ContextFactory().CreateDbContext(Array.Empty<string>());

        if (section == "Меню" || section == "Блюда")
        {
            Columns("ID", "Блюдо", "Категория", "Цена");
            grid.Columns[0].ValueType = typeof(int);
            grid.Columns[3].ValueType = typeof(decimal);

            int categoryId = Convert.ToInt32(categoryFilter.SelectedValue);

            foreach (Product product in db.Products.ToList())
            {
                Category? category = db.Categories.Find(product.CategoryId);

                if (category != null && Matches(product.Name, category.Name))
                {
                    if (categoryId == 0 || product.CategoryId == categoryId)
                    {
                        grid.Rows.Add(product.Id, product.Name, category.Name, product.Price);
                    }
                }
            }

            SortProducts();
        }
        else if (section == "Клиенты")
        {
            Columns("ID", "Имя", "Телефон");
            foreach (Customer customer in db.Customers.ToList())
            {
                if (Matches(customer.Name, customer.Phone))
                    grid.Rows.Add(customer.Id, customer.Name, customer.Phone);
            }
        }
        else if (section == "Заказы")
        {
            ShowOrders(db);
        }
        else if (section == "Сотрудники")
        {
            Columns("ID", "Имя");
            foreach (Employee employee in db.Employees.ToList())
            {
                if (Matches(employee.Name))
                    grid.Rows.Add(employee.Id, employee.Name);
            }
        }
        else if (section == "Категории")
        {
            Columns("ID", "Название");
            foreach (Category category in db.Categories.ToList())
            {
                if (Matches(category.Name))
                    grid.Rows.Add(category.Id, category.Name);
            }
        }
        else if (section == "Способы оплаты")
        {
            Columns("ID", "Название");
            foreach (PaymentMethod method in db.PaymentMethods.ToList())
            {
                if (Matches(method.Name))
                    grid.Rows.Add(method.Id, method.Name);
            }
        }
    }

    private void SortProducts()
    {
        if (grid.Rows.Count < 2)
            return;

        if (sortFilter.SelectedIndex == 1)
            grid.Sort(grid.Columns[1], System.ComponentModel.ListSortDirection.Ascending);
        else if (sortFilter.SelectedIndex == 2)
            grid.Sort(grid.Columns[1], System.ComponentModel.ListSortDirection.Descending);
        else if (sortFilter.SelectedIndex == 3)
            grid.Sort(grid.Columns[3], System.ComponentModel.ListSortDirection.Ascending);
        else if (sortFilter.SelectedIndex == 4)
            grid.Sort(grid.Columns[3], System.ComponentModel.ListSortDirection.Descending);
        else
            grid.Sort(grid.Columns[0], System.ComponentModel.ListSortDirection.Ascending);
    }

    private void ShowOrders(SouvlakiContext db)
    {
        Columns("ID", "Дата", "Клиент", "Сотрудник", "Блюда", "Оплата", "Сумма", "Статус");
        grid.Columns[0].ValueType = typeof(int);
        grid.Columns[0].FillWeight = 35;
        grid.Columns[4].FillWeight = 230;
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        List<OrderItem> items = db.OrderItems.ToList();
        List<Payment> payments = db.Payments.ToList();

        foreach (Order order in db.Orders.ToList())
        {
            Customer? customer = db.Customers.Find(order.CustomerId);
            Employee? employee = db.Employees.Find(order.EmployeeId);
            if (customer == null || employee == null)
                continue;

            string dishes = "";
            foreach (OrderItem item in items)
            {
                if (item.OrderId != order.Id)
                    continue;

                Product? product = db.Products.Find(item.ProductId);
                if (product == null)
                    continue;

                if (dishes != "")
                    dishes += ", ";

                dishes += product.Name + " x " + item.Quantity;
            }

            string methodName = "";
            decimal amount = 0;
            foreach (Payment payment in payments)
            {
                if (payment.OrderId != order.Id)
                    continue;

                PaymentMethod? method = db.PaymentMethods.Find(payment.PaymentMethodId);
                if (method != null && methodName == "")
                    methodName = method.Name;

                amount += payment.Amount;
            }

            if (Matches(order.Id.ToString(), customer.Name, customer.Phone, dishes, order.Status))
                grid.Rows.Add(order.Id, order.Date.ToString("dd.MM.yyyy"), customer.Name,
                    employee.Name, dishes, methodName, amount, order.Status);
        }

        grid.Sort(grid.Columns[0], System.ComponentModel.ListSortDirection.Descending);
        if (grid.Rows.Count > 0)
            grid.CurrentCell = grid.Rows[0].Cells[0];
    }

    private void EditRecord(int id)
    {
        if (section == "Меню" || !isAdmin)
            return;

        using SouvlakiContext db = new ContextFactory().CreateDbContext(Array.Empty<string>());

        if (section == "Заказы")
        {
            using OrderForm order = new OrderForm(db, new Cart(), id, isAdmin);
            if (order.ShowDialog(this) == DialogResult.OK) Reload();
            return;
        }

        using EditForm form = new EditForm(section, section == "Клиенты", section == "Блюда");

        if (section == "Клиенты")
        {
            Customer? customer = new Customer();
            if (id != 0)
                customer = db.Customers.Find(id);
            if (customer == null)
                return;

            form.NameInput.Text = customer.Name;
            form.PhoneInput.Text = customer.Phone;
            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            customer.Name = form.NameInput.Text.Trim();
            customer.Phone = form.PhoneInput.Text.Trim();
            if (id == 0)
                db.Customers.Add(customer);
        }
        else if (section == "Блюда")
        {
            Product? product = new Product();
            if (id != 0)
                product = db.Products.Find(id);
            if (product == null)
                return;

            form.NameInput.Text = product.Name;
            if (id != 0)
                form.PriceInput.Value = product.Price;

            form.CategoryInput.DisplayMember = "Name";
            form.CategoryInput.ValueMember = "Id";
            form.CategoryInput.DataSource = db.Categories.ToList();
            if (id != 0)
                form.CategoryInput.SelectedValue = product.CategoryId;

            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            product.Name = form.NameInput.Text.Trim();
            product.Price = form.PriceInput.Value;
            product.CategoryId = Convert.ToInt32(form.CategoryInput.SelectedValue);
            if (id == 0)
                db.Products.Add(product);
        }
        else if (section == "Сотрудники")
        {
            Employee? employee = new Employee();
            if (id != 0)
                employee = db.Employees.Find(id);
            if (employee == null)
                return;

            form.NameInput.Text = employee.Name;
            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            employee.Name = form.NameInput.Text.Trim();
            if (id == 0)
                db.Employees.Add(employee);
        }
        else if (section == "Категории")
        {
            Category? category = new Category();
            if (id != 0)
                category = db.Categories.Find(id);
            if (category == null)
                return;

            form.NameInput.Text = category.Name;
            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            category.Name = form.NameInput.Text.Trim();
            if (id == 0)
                db.Categories.Add(category);
        }
        else if (section == "Способы оплаты")
        {
            PaymentMethod? method = new PaymentMethod();
            if (id != 0)
                method = db.PaymentMethods.Find(id);
            if (method == null)
                return;

            form.NameInput.Text = method.Name;
            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            method.Name = form.NameInput.Text.Trim();
            if (id == 0)
                db.PaymentMethods.Add(method);
        }
        else
        {
            return;
        }

        db.SaveChanges();
        Reload();
    }
}
