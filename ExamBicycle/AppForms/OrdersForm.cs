using ExamBicycle.AppModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace ExamBicycle.AppForms
{
    public partial class OrdersForm : Form
    {
        private Users_import _currentUser;

        // Строка таблицы заказов для отображения
        private class OrderRow
        {
            public int id { get; set; }
            public string DateDisplay { get; set; }
            public string ClientFio { get; set; }
            public int TotalSum { get; set; }
            public Orders_import Order { get; set; }
        }

        public OrdersForm()
        {
            InitializeComponent();
        }

        public OrdersForm(Users_import user) : this()
        {
            _currentUser = user;
        }

        private void OrdersForm_Load(object sender, EventArgs e)
        {
            if (_currentUser == null)
                return;

            RefreshOrders();
        }

        private void RefreshOrders()
        {
            List<Orders_import> orders = Program.context.Orders_import
                .Include(o => o.Users_import)
                .Include(o => o.Order_Items)
                .OrderByDescending(o => o.Дата_заказа)
                .ThenByDescending(o => o.id)
                .ToList();

            OrdersDataGridView.DataSource = orders.Select(o => new OrderRow
            {
                id = o.id,
                DateDisplay = o.Дата_заказа.ToString("dd.MM.yyyy"),
                ClientFio = o.Users_import.Фамилия + " " + o.Users_import.Имя + " " + o.Users_import.Отчество,
                TotalSum = o.Order_Items.Sum(i => i.Количество * i.Цена_за_единицу),
                Order = o
            }).ToList();
        }

        private Orders_import GetSelectedOrder()
        {
            if (OrdersDataGridView.CurrentRow == null)
                return null;

            return ((OrderRow)OrdersDataGridView.CurrentRow.DataBoundItem).Order;
        }

        private void AddOrderBtn_Click(object sender, EventArgs e)
        {
            // выбор товаров из каталога в режиме оформления нового заказа
            using (MainForm selectForm = new MainForm(_currentUser, true))
            {
                this.Hide();
                selectForm.ShowDialog();
                this.Show();
            }

            RefreshOrders();
        }

        private void OpenSelectedOrder()
        {
            Orders_import order = GetSelectedOrder();

            if (order == null)
            {
                MessageBox.Show("Выберите заказ в таблице, состав которого нужно посмотреть.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OrderForm orderForm = new OrderForm(order, _currentUser.Roles.name == "Администратор"))
            {
                orderForm.ShowDialog(this);
            }

            RefreshOrders();
        }

        private void ViewOrderBtn_Click(object sender, EventArgs e)
        {
            OpenSelectedOrder();
        }

        private void OrdersDataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OpenSelectedOrder();
        }

        private void DeleteOrderBtn_Click(object sender, EventArgs e)
        {
            Orders_import order = GetSelectedOrder();

            if (order == null)
            {
                MessageBox.Show("Выберите заказ в таблице, который нужно удалить.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string date = order.Дата_заказа.ToString("dd.MM.yyyy");
            string clientFio = order.Users_import.Фамилия + " " + order.Users_import.Имя + " " + order.Users_import.Отчество;

            DialogResult result = MessageBox.Show("Удалить заказ №" + order.id + " от " + date + " клиента " + clientFio + "? Все товарные позиции заказа будут удалены, а товары вернутся в наличие.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            int orderId = order.id;

            try
            {
                foreach (Order_Items item in order.Order_Items.ToList())
                {
                    // возвращаем товар в наличие
                    Stock_Items_import stock = Program.context.Stock_Items_import
                        .FirstOrDefault(s => s.Наименование_товара == item.Товар && s.Размер_рамы == item.Размер_рамы);

                    if (stock == null)
                    {
                        stock = new Stock_Items_import();
                        stock.id = (Program.context.Stock_Items_import.Max(s => (int?)s.id) ?? 0) + 1;
                        stock.Наименование_товара = item.Товар;
                        stock.Размер_рамы = item.Размер_рамы;
                        stock.Количество_доступное_для_заказа = 0;
                        Program.context.Stock_Items_import.Add(stock);
                    }

                    stock.Количество_доступное_для_заказа += item.Количество;
                    Program.context.Order_Items.Remove(item);
                }

                Program.context.Orders_import.Remove(order);
                Program.context.SaveChanges();
            }
            catch (Exception ex)
            {
                RevertChanges();
                MessageBox.Show("Не удалось удалить заказ: " + ex.Message + "\nПовторите попытку.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            RefreshOrders();
            MessageBox.Show("Заказ №" + orderId + " удалён. Товары возвращены в наличие.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Отменяет несохранённые изменения в контексте, если сохранить в базу не удалось
        private void RevertChanges()
        {
            foreach (var entry in Program.context.ChangeTracker.Entries().ToList())
            {
                if (entry.State == EntityState.Added)
                    entry.State = EntityState.Detached;
                else if (entry.State == EntityState.Modified)
                {
                    entry.CurrentValues.SetValues(entry.OriginalValues);
                    entry.State = EntityState.Unchanged;
                }
                else if (entry.State == EntityState.Deleted)
                    entry.State = EntityState.Unchanged;
            }
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
