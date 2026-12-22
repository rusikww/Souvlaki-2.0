using Souvlaki.Models;

namespace Souvlaki;

public class OrderForm : Form
{
    private readonly Cart cart;
    private readonly int orderId;
    private readonly ComboBox customer = new ComboBox();
    private readonly ComboBox employee = new ComboBox();
    private readonly ComboBox method = new ComboBox();
    private readonly ComboBox status = new ComboBox();
    private readonly ComboBox dish = new ComboBox();
    private readonly Label total = new Label { AutoSize = true, Padding = new Padding(6) };
    private readonly DataGridView grid = new DataGridView
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    public OrderForm(SouvlakiContext db, Cart cart, int id, bool isAdmin)
    {
        if (!isAdmin && id != 0)
            throw new UnauthorizedAccessException("Менеджер может только создавать заказы.");

        this.cart = cart;
        orderId = id;
        Text = id == 0 ? "Корзина" : "Заказ № " + id;
        ClientSize = new Size(860, 410);
        MinimumSize = new Size(870, 340);
        StartPosition = FormStartPosition.CenterParent;

        FlowLayoutPanel top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 88, Padding = new Padding(6) };
        AddList(top, "Клиент", customer, db.Customers.ToList());
        AddList(top, "Сотрудник", employee, db.Employees.ToList());
        AddList(top, "Оплата", method, db.PaymentMethods.ToList());
        top.SetFlowBreak(method, true);
        AddList(top, "Блюдо", dish, db.Products.ToList());
        dish.Width = 210;
        Button add = new Button { Text = "Добавить блюдо", AutoSize = true };
        top.Controls.Add(add);
        add.Click += Add_Click;

        if (isAdmin)
        {
            status.DropDownStyle = ComboBoxStyle.DropDownList;
            status.Items.AddRange(new[] { "Новый", "Готовится", "Готов", "Выдан", "Отменён" });
            status.SelectedIndex = 0;
            top.Controls.Add(new Label { Text = "Статус", AutoSize = true, Padding = new Padding(5) });
            top.Controls.Add(status);
        }

        if (id != 0)
        {
            Order order = db.Orders.Single(x => x.Id == id);
            Payment payment = db.Payments.Single(x => x.OrderId == id);
            customer.SelectedValue = order.CustomerId;
            employee.SelectedValue = order.EmployeeId;
            method.SelectedValue = payment.PaymentMethodId;
            status.SelectedItem = order.Status;
            cart.Items.AddRange(db.OrderItems.Where(x => x.OrderId == id).ToList());
        }

        grid.Columns.Add("Name", "Блюдо");
        grid.Columns.Add("Price", "Цена, руб.");
        grid.Columns.Add("Quantity", "Количество");
        grid.Columns.Add("Sum", "Сумма, руб.");
        foreach (DataGridViewColumn column in grid.Columns)
            column.SortMode = DataGridViewColumnSortMode.NotSortable;

        FlowLayoutPanel bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, Padding = new Padding(6) };
        Button less = new Button { Text = "− 1", Height = 29 };
        Button more = new Button { Text = "+ 1", Height = 29 };
        Button remove = new Button { Text = "Убрать", Height = 29 };
        Button save = new Button { Text = id == 0 ? "Оформить заказ" : "Сохранить заказ", AutoSize = true };
        bottom.Controls.AddRange(new Control[] { less, more, remove, total, save });
        less.Click += Quantity_Click;
        more.Click += Quantity_Click;
        more.Tag = 1;
        less.Tag = -1;
        remove.Click += Remove_Click;
        save.Click += Save_Click;
        Controls.Add(grid);
        Controls.Add(bottom);
        Controls.Add(top);
        RefreshCart(0);
    }

    private static void AddList(FlowLayoutPanel panel, string title, ComboBox box, object data)
    {
        panel.Controls.Add(new Label { Text = title, AutoSize = true, Padding = new Padding(5) });
        box.BindingContext = new BindingContext();
        box.DropDownStyle = ComboBoxStyle.DropDownList;
        box.Width = 165;
        box.DisplayMember = "Name";
        box.ValueMember = "Id";
        box.DataSource = data;
        panel.Controls.Add(box);
    }

    private void RefreshCart(int index)
    {
        grid.Rows.Clear();
        foreach (OrderItem item in cart.Items)
        {
            string name = "Блюдо № " + item.ProductId;
            foreach (Product product in dish.Items)
                if (product.Id == item.ProductId)
                    name = product.Name;
            grid.Rows.Add(name, item.Price, item.Quantity, item.Price * item.Quantity);
        }

        if (grid.Rows.Count > 0)
            grid.CurrentCell = grid.Rows[Math.Min(index, grid.Rows.Count - 1)].Cells[0];
        total.Text = "Итого: " + cart.Total().ToString("0.00") + " руб.";
    }

    private void Add_Click(object? sender, EventArgs e)
    {
        if (dish.SelectedItem is Product product)
        {
            if (!cart.Add(product))
                MessageBox.Show("Максимум 100 штук одного блюда.", "Количество");
            RefreshCart(cart.Items.FindIndex(x => x.ProductId == product.Id));
        }
    }

    private void Quantity_Click(object? sender, EventArgs e)
    {
        if (grid.CurrentRow == null || sender is not Button button) return;
        int index = grid.CurrentRow.Index;
        OrderItem item = cart.Items[index];
        if (!cart.SetQuantity(item, item.Quantity + Convert.ToInt32(button.Tag)))
            MessageBox.Show("Допустимо от 1 до 100. Для удаления нажмите «Убрать».", "Количество");
        RefreshCart(index);
    }

    private void Remove_Click(object? sender, EventArgs e)
    {
        if (grid.CurrentRow == null) return;
        int index = grid.CurrentRow.Index;
        cart.Items.RemoveAt(index);
        RefreshCart(index);
    }

    private void Save_Click(object? sender, EventArgs e)
    {
        if (customer.SelectedValue == null || employee.SelectedValue == null ||
            method.SelectedValue == null || cart.Items.Count == 0)
        {
            MessageBox.Show("Выберите клиента, сотрудника, оплату и хотя бы одно блюдо.", "Проверьте заказ");
            return;
        }

        decimal amount = cart.Total();
        if (amount > 99999999.99m)
        {
            MessageBox.Show("Слишком большая сумма заказа.");
            return;
        }

        string state = status.SelectedItem as string ?? "Новый";
        string question = $"Сохранить заказ на {amount:0.00} руб.? Статус: {state}";
        if (MessageBox.Show(question, "Подтверждение", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

        try
        {
            using var db = new ContextFactory().CreateDbContext(Array.Empty<string>());
            using var transaction = db.Database.BeginTransaction();
            Order order;
            Payment payment;
            if (orderId == 0)
            {
                order = new Order { Date = DateTime.Now };
                db.Orders.Add(order);
                payment = new Payment();
            }
            else
            {
                order = db.Orders.Single(x => x.Id == orderId);
                payment = db.Payments.Single(x => x.OrderId == orderId);
                db.OrderItems.RemoveRange(db.OrderItems.Where(x => x.OrderId == orderId));
            }

            order.CustomerId = (int)customer.SelectedValue;
            order.EmployeeId = (int)employee.SelectedValue;
            order.Status = state;
            db.SaveChanges();

            foreach (OrderItem item in cart.Items)
            {
                db.OrderItems.Add(new OrderItem
                {
                    OrderId = order.Id, ProductId = item.ProductId,
                    Quantity = item.Quantity, Price = item.Price
                });
            }

            payment.OrderId = order.Id;
            payment.PaymentMethodId = (int)method.SelectedValue;
            payment.Amount = amount;
            if (orderId == 0) db.Payments.Add(payment);
            db.SaveChanges();
            transaction.Commit();
            cart.Items.Clear();
            DialogResult = DialogResult.OK;
        }
        catch (Exception)
        {
            MessageBox.Show("Заказ не сохранён. Проверьте подключение и данные заказа.", "Ошибка");
        }
    }
}
