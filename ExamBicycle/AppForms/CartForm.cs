using ExamBicycle.AppModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace ExamBicycle.AppForms
{
    public partial class CartForm : Form
    {
        private Users_import _currentUser;

        // Ссылка на корзину главной формы
        private List<CartItem> _cartItems;

        public CartForm()
        {
            InitializeComponent();
        }

        public CartForm(Users_import user, List<CartItem> cartItems) : this()
        {
            _currentUser = user;
            _cartItems = cartItems;
        }

        private void CartForm_Load(object sender, EventArgs e)
        {
            if (_currentUser == null || _cartItems == null)
                return;

            // клиента выбирает только менеджер или администратор
            string role = _currentUser.Roles.name;
            bool canChooseClient = role == "Администратор" || role == "Менеджер";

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
            CartDataGridView.DataSource = null;
            CartDataGridView.DataSource = _cartItems.ToList();

            int total = _cartItems.Sum(i => i.Sum);
            TotalLabel.Text = "Итого: " + total.ToString("N0") + " ₽";
        }

        private CartItem GetSelectedItem()
        {
            if (CartDataGridView.CurrentRow == null)
                return null;

            return CartDataGridView.CurrentRow.DataBoundItem as CartItem;
        }

        private void CartDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            CartItem item = GetSelectedItem();

            if (item == null)
                return;

            int available = GetAvailable(item.Product.id, item.Size.id);

            if (available < 1)
                available = 1;

            QuantityNumericUpDown.Maximum = available;

            decimal value = item.Quantity;

            if (value > QuantityNumericUpDown.Maximum)
                value = QuantityNumericUpDown.Maximum;

            if (value < QuantityNumericUpDown.Minimum)
                value = QuantityNumericUpDown.Minimum;

            QuantityNumericUpDown.Value = value;
        }

        private void ChangeQuantityBtn_Click(object sender, EventArgs e)
        {
            CartItem item = GetSelectedItem();

            if (item == null)
            {
                MessageBox.Show("Выберите позицию в таблице, количество которой нужно изменить.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int newQuantity = (int)QuantityNumericUpDown.Value;
            int available = GetAvailable(item.Product.id, item.Size.id);

            if (newQuantity > available)
            {
                MessageBox.Show("Товара «" + item.Product.Наименование_товара + "» размера " + item.Size.Размер_рамы + " доступно для заказа " + available + " шт. Укажите количество не больше " + available + ".",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            item.Quantity = newQuantity;
            RefreshCart();
        }

        private void RemoveItemBtn_Click(object sender, EventArgs e)
        {
            CartItem item = GetSelectedItem();

            if (item == null)
            {
                MessageBox.Show("Выберите позицию в таблице, которую нужно удалить.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Удалить из корзины товар «" + item.Product.Наименование_товара + "» размера " + item.Size.Размер_рамы + "?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            _cartItems.Remove(item);
            RefreshCart();
        }

        private void ConfirmOrderBtn_Click(object sender, EventArgs e)
        {
            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста. Добавьте товары из каталога, чтобы оформить заказ.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string role = _currentUser.Roles.name;
            int clientId = _currentUser.id;

            if (role == "Администратор" || role == "Менеджер")
            {
                if (ClientComboBox.SelectedValue == null)
                {
                    MessageBox.Show("Выберите клиента, на которого оформляется заказ.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                clientId = (int)ClientComboBox.SelectedValue;
            }

            // проверяем, что товара достаточно на складе
            foreach (CartItem item in _cartItems)
            {
                int available = GetAvailable(item.Product.id, item.Size.id);

                if (item.Quantity > available)
                {
                    MessageBox.Show("Товара «" + item.Product.Наименование_товара + "» размера " + item.Size.Размер_рамы + " доступно только " + available + " шт., а в заказе указано " + item.Quantity + " шт. Измените количество или удалите позицию.",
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

                foreach (CartItem cartItem in _cartItems)
                {
                    Order_Items orderItem = new Order_Items();
                    orderItem.id = itemId;
                    orderItem.Заказ = orderId;
                    orderItem.Товар = cartItem.Product.id;
                    orderItem.Размер_рамы = cartItem.Size.id;
                    orderItem.Количество = cartItem.Quantity;
                    orderItem.Цена_за_единицу = cartItem.Price;
                    Program.context.Order_Items.Add(orderItem);

                    // списываем товар с наличия
                    Stock_Items_import stock = Program.context.Stock_Items_import
                        .FirstOrDefault(s => s.Наименование_товара == cartItem.Product.id && s.Размер_рамы == cartItem.Size.id);
                    if (stock != null)
                        stock.Количество_доступное_для_заказа -= cartItem.Quantity;

                    itemId++;
                }

                Program.context.SaveChanges();
            }
            catch (Exception ex)
            {
                RevertChanges();
                MessageBox.Show("Не удалось оформить заказ: " + ex.Message + "\nПроверьте соединение с базой данных и повторите попытку.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _cartItems.Clear();

            MessageBox.Show("Заказ №" + orderId + " успешно оформлен. Дата заказа: " + DateTime.Today.ToString("dd.MM.yyyy") + ".",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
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
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
