using ExamBicycle.AppModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace ExamBicycle.AppForms
{
    public partial class OrderForm : Form
    {
        private Orders_import _order;

        // Редактирование доступно только администратору
        private bool _canEdit;

        private List<Order_Items> _items = new List<Order_Items>();

        // Строка таблицы состава заказа для отображения
        private class OrderItemRow
        {
            public string ProductDisplay { get; set; }
            public string SizeDisplay { get; set; }
            public int Количество { get; set; }
            public int Цена_за_единицу { get; set; }
            public int Sum { get; set; }
            public Order_Items Item { get; set; }
        }

        public OrderForm()
        {
            InitializeComponent();
        }

        public OrderForm(Orders_import order, bool canEdit) : this()
        {
            _order = order;
            _canEdit = canEdit;
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            if (_order == null)
                return;

            OrderTitleLabel.Text = "Заказ №" + _order.id;
            ClientLabel.Text = "Клиент: " + _order.Users_import.Фамилия + " " + _order.Users_import.Имя + " " + _order.Users_import.Отчество;
            OrderDatePicker.Value = _order.Дата_заказа;
            OrderDatePicker.Enabled = _canEdit;

            DeleteItemBtn.Visible = _canEdit;
            SaveBtn.Visible = _canEdit;

            RefreshItems();
        }

        private void RefreshItems()
        {
            _items = Program.context.Order_Items
                .Include(i => i.Products_import.Manufacter)
                .Include(i => i.Sizes_import)
                .Where(i => i.Заказ == _order.id)
                .OrderBy(i => i.id)
                .ToList();

            ItemsDataGridView.DataSource = _items.Select(i => new OrderItemRow
            {
                ProductDisplay = i.Products_import.Manufacter.manufacture_name + " | " + i.Products_import.Наименование_товара,
                SizeDisplay = i.Sizes_import.Размер_рамы.ToString(),
                Количество = i.Количество,
                Цена_за_единицу = i.Цена_за_единицу,
                Sum = i.Количество * i.Цена_за_единицу,
                Item = i
            }).ToList();

            TotalLabel.Text = "Итого: " + _items.Sum(i => i.Количество * i.Цена_за_единицу).ToString("N0") + " ₽";
        }

        private void DeleteItemBtn_Click(object sender, EventArgs e)
        {
            if (!_canEdit)
                return;

            Order_Items item = ItemsDataGridView.CurrentRow == null ? null : ((OrderItemRow)ItemsDataGridView.CurrentRow.DataBoundItem).Item;

            if (item == null)
            {
                MessageBox.Show("Выберите позицию в таблице, которую нужно удалить.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_items.Count <= 1)
            {
                MessageBox.Show("Нельзя удалить единственную позицию заказа. Если заказ больше не нужен, закройте форму и удалите заказ целиком в списке заказов.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string productName = item.Products_import.Manufacter.manufacture_name + " | " + item.Products_import.Наименование_товара;

            DialogResult result = MessageBox.Show("Удалить позицию «" + productName + "» размера " + item.Sizes_import.Размер_рамы + " в количестве " + item.Количество + " шт.? Товар вернётся в наличие.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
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
                Program.context.SaveChanges();
            }
            catch (Exception ex)
            {
                RevertChanges();
                MessageBox.Show("Не удалось удалить позицию заказа: " + ex.Message + "\nПовторите попытку.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            RefreshItems();
            MessageBox.Show("Позиция удалена из заказа, товар возвращён в наличие.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (!_canEdit)
                return;

            DateTime newDate = OrderDatePicker.Value.Date;

            if (newDate > DateTime.Today)
            {
                MessageBox.Show("Дата заказа не может быть позже сегодняшней. Укажите корректную дату заказа.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newDate != _order.Дата_заказа.Date)
            {
                try
                {
                    _order.Дата_заказа = newDate;
                    Program.context.SaveChanges();
                }
                catch (Exception ex)
                {
                    RevertChanges();
                    MessageBox.Show("Не удалось сохранить изменения: " + ex.Message + "\nПовторите попытку.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            MessageBox.Show("Изменения сохранены.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            this.Close();
        }
    }
}
