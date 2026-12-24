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
        if (id == 0)
            Text = "Корзина";
        else
            Text = "Заказ № " + id;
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
            Order order = GetOrder(db, id);
            Payment payment = GetPayment(db, id);
            customer.SelectedValue = order.CustomerId;
            employee.SelectedValue = order.EmployeeId;
            method.SelectedValue = payment.PaymentMethodId;
            status.SelectedItem = order.Status;
            foreach (OrderItem item in db.OrderItems.ToList())
            {
                if (item.OrderId == id)
                    cart.Items.Add(item);
            }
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
        Button save = new Button { AutoSize = true };
        if (id == 0)
            save.Text = "Оформить заказ";
        else
            save.Text = "Сохранить заказ";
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

    private static Order GetOrder(SouvlakiContext db, int id)
    {
        Order? order = db.Orders.Find(id);
        if (order == null)
            throw new Exception("Заказ не найден.");

        return order;
    }

    private static Payment GetPayment(SouvlakiContext db, int id)
    {
        Payment? result = null;
        foreach (Payment payment in db.Payments.ToList())
        {
            if (payment.OrderId == id)
            {
                if (result != null)
                    throw new Exception("У заказа несколько оплат.");
                result = payment;
            }
        }

        if (result == null)
            throw new Exception("Оплата не найдена.");

        return result;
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
        {
            if (index >= grid.Rows.Count)
                index = grid.Rows.Count - 1;
            if (index < 0)
                index = 0;
            grid.CurrentCell = grid.Rows[index].Cells[0];
        }
        total.Text = "Итого: " + cart.Total().ToString("0.00") + " руб.";
    }

    private void Add_Click(object? sender, EventArgs e)
    {
        if (dish.SelectedItem == null)
            return;

        Product product = (Product)dish.SelectedItem;
        if (!cart.Add(product))
            MessageBox.Show("Максимум 100 штук одного блюда.", "Количество");

        for (int i = 0; i < cart.Items.Count; i++)
        {
            if (cart.Items[i].ProductId == product.Id)
            {
                RefreshCart(i);
                return;
            }
        }
        RefreshCart(0);
    }

    private void Quantity_Click(object? sender, EventArgs e)
    {
        if (grid.CurrentRow == null || sender == null)
            return;

        Button button = (Button)sender;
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
        cart.RemoveAt(index);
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

        string state = "Новый";
        if (status.SelectedItem != null)
            state = (string)status.SelectedItem;

        string question = "Сохранить заказ на " + amount.ToString("0.00") + " руб.? Статус: " + state;
        if (MessageBox.Show(question, "Подтверждение", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

        try
        {
            using SouvlakiContext db = ContextFactory.Open();
            using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction = db.Database.BeginTransaction();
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
                order = GetOrder(db, orderId);
                payment = GetPayment(db, orderId);
                foreach (OrderItem item in db.OrderItems.ToList())
                {
                    if (item.OrderId == orderId)
                        db.OrderItems.Remove(item);
                }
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
