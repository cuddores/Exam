using ExamBicycle.AppModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ExamBicycle.AppForms
{
    public partial class CartForm : Form
    {
        private Users_import _currentUser;

        // Ссылка на корзину главной формы
        private List<Order_Items> _items;

        public CartForm()
        {
            InitializeComponent();
        }

        public CartForm(Users_import user, List<Order_Items> items) : this()
        {
            _currentUser = user;
            _items = items;
        }

        private void CartForm_Load(object sender, EventArgs e)
        {
            if (_currentUser == null || _items == null)
                return;

            // клиента выбирает только менеджер (2) или администратор (1)
            bool canChooseClient = _currentUser.Роль == 1 || _currentUser.Роль == 2;

            ClientLabel.Visible = canChooseClient;
            ClientComboBox.Visible = canChooseClient;

            if (canChooseClient)
            {
                List<Users_import> users = Program.context.Users_import.OrderBy(u => u.Фамилия).ThenBy(u => u.Имя).ToList();

                ClientComboBox.DataSource = users.Select(u => new
                {
                    u.id,
                    Fio = u.Фамилия + " " + u.Имя + " " + u.Отчество
                }).ToList();

                ClientComboBox.DisplayMember = "Fio";
                ClientComboBox.ValueMember = "id";
                ClientComboBox.SelectedValue = _currentUser.id;
            }

            RefreshCart();
        }

        // Доступное для заказа количество товара указанного размера
        private int GetAvailable(int productId, int sizeId)
        {
            Stock_Items_import stock = Program.context.Stock_Items_import
                .FirstOrDefault(s => s.Наименование_товара == productId && s.Размер_рамы == sizeId);

            return stock == null ? 0 : stock.Количество_доступное_для_заказа;
        }

        private void RefreshCart()
        {
            CartDataGridView.Rows.Clear();
            int total = 0;

            foreach (Order_Items item in _items)
            {
                int sum = item.Количество * item.Цена_за_единицу;

                CartDataGridView.Rows.Add(
                    item.Products_import.Manufacter.manufacture_name + " | " + item.Products_import.Наименование_товара,
                    item.Sizes_import.Размер_рамы,
                    item.Количество,
                    item.Цена_за_единицу,
                    sum);

                total += sum;
            }

            TotalLabel.Text = "Итого: " + total.ToString("N0") + " ₽";
        }

        private Order_Items GetSelectedItem()
        {
            if (CartDataGridView.CurrentRow == null)
                return null;

            return _items[CartDataGridView.CurrentRow.Index];
        }

        private void CartDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            Order_Items item = GetSelectedItem();

            if (item == null)
                return;

            int available = GetAvailable(item.Товар, item.Размер_рамы);

            if (available < 1)
                available = 1;

            QuantityNumericUpDown.Maximum = available;

            decimal value = item.Количество;

            if (value > QuantityNumericUpDown.Maximum)
                value = QuantityNumericUpDown.Maximum;

            if (value < QuantityNumericUpDown.Minimum)
                value = QuantityNumericUpDown.Minimum;

            QuantityNumericUpDown.Value = value;
        }

        private void ChangeQuantityBtn_Click(object sender, EventArgs e)
        {
            Order_Items item = GetSelectedItem();

            if (item == null)
            {
                MessageBox.Show("Выберите позицию в таблице, количество которой нужно изменить.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int newQuantity = (int)QuantityNumericUpDown.Value;
            int available = GetAvailable(item.Товар, item.Размер_рамы);

            if (newQuantity > available)
            {
                MessageBox.Show("Товара «" + item.Products_import.Наименование_товара + "» размера " + item.Sizes_import.Размер_рамы + " доступно для заказа " + available + " шт. Укажите количество не больше " + available + ".",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            item.Количество = newQuantity;
            RefreshCart();
        }

        private void RemoveItemBtn_Click(object sender, EventArgs e)
        {
            Order_Items item = GetSelectedItem();

            if (item == null)
            {
                MessageBox.Show("Выберите позицию в таблице, которую нужно удалить.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Удалить из корзины товар «" + item.Products_import.Наименование_товара + "» размера " + item.Sizes_import.Размер_рамы + "?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            _items.Remove(item);
            RefreshCart();
        }

        private void ConfirmOrderBtn_Click(object sender, EventArgs e)
        {
            if (_items.Count == 0)
            {
                MessageBox.Show("Корзина пуста. Добавьте товары из каталога, чтобы оформить заказ.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int clientId = _currentUser.id;

            if (_currentUser.Роль == 1 || _currentUser.Роль == 2)
            {
                if (ClientComboBox.SelectedValue == null)
                {
                    MessageBox.Show("Выберите клиента, на которого оформляется заказ.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                clientId = (int)ClientComboBox.SelectedValue;
            }

            // проверяем, что товара достаточно на складе
            foreach (Order_Items item in _items)
            {
                int available = GetAvailable(item.Товар, item.Размер_рамы);

                if (item.Количество > available)
                {
                    MessageBox.Show("Товара «" + item.Products_import.Наименование_товара + "» размера " + item.Sizes_import.Размер_рамы + " доступно только " + available + " шт., а в заказе указано " + item.Количество + " шт. Измените количество или удалите позицию.",
                        "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            int orderId = 0;

            try
            {
                orderId = (Program.context.Orders_import.Max(o => (int?)o.id) ?? 0) + 1;
                int itemId = (Program.context.Order_Items.Max(i => (int?)i.id) ?? 0) + 1;

                Orders_import order = new Orders_import();
                order.id = orderId;
                order.Дата_заказа = DateTime.Today;
                order.Пользователь = clientId;
                Program.context.Orders_import.Add(order);

                foreach (Order_Items item in _items)
                {
                    item.id = itemId;
                    item.Заказ = orderId;
                    Program.context.Order_Items.Add(item);

                    // списываем товар с наличия
                    Stock_Items_import stock = Program.context.Stock_Items_import
                        .FirstOrDefault(s => s.Наименование_товара == item.Товар && s.Размер_рамы == item.Размер_рамы);
                    if (stock != null)
                        stock.Количество_доступное_для_заказа -= item.Количество;

                    itemId++;
                }

                Program.context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось оформить заказ: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _items.Clear();

            MessageBox.Show("Заказ №" + orderId + " успешно оформлен. Дата заказа: " + DateTime.Today.ToString("dd.MM.yyyy") + ".",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
