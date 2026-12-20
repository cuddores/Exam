using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ExamBicycle.AppForms;
using ExamBicycle.AppModels;
using ExamBicycle.CustomUserControl;

namespace ExamBicycle.AppForms
{
    public partial class MainForm : Form
    {
        // null, если пользователь вошёл как гость
        private Users_import _currentUser;

        // Товары, выбранные в корзину до оформления заказа
        private List<CartItem> _cart = new List<CartItem>();

        // Режим выбора товаров для нового заказа (открывается из списка заказов)
        private bool _orderSelectionMode;

        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(Users_import user, bool orderSelectionMode = false) : this()
        {
            _currentUser = user;
            _orderSelectionMode = orderSelectionMode;
        }

        private BikeUserControl CreateProductCard(Products_import product)
        {
            BikeUserControl card = new BikeUserControl(product);
            card.ProductClicked += Card_ProductClicked;
            return card;
        }

        private void ShowProducts()
        {
            List<Products_import> products = Program.context.Products_import.OrderBy(p => p.Наименование_товара).ToList();

            foreach (Products_import prod in products)
            {
                CatalogFlowLayout.Controls.Add(CreateProductCard(prod));
            }
        }

        private void ShowUserName()
        {
            fioLabel.Text = _currentUser.Фамилия + " " + _currentUser.Имя + " " + _currentUser.Отчество;
            fioLabel.Visible = true;
            fioLabel.BringToFront();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            List<Categories> categories = Program.context.Categories.ToList();
            categories.Insert(0, new Categories { id = 0, category_name = "Все категории" });

            FilterComboBox.DataSource = categories;
            FilterComboBox.DisplayMember = "category_name";
            FilterComboBox.ValueMember = "id";

            SortComboBox.Items.Add("Цена по возрастанию");
            SortComboBox.Items.Add("Цена по убыванию");

            if (_currentUser != null)
            {
                ShowUserName();

                // корзина доступна всем авторизованным пользователям
                BinBtn.Visible = true;

                // список заказов доступен только менеджеру и администратору
                string role = _currentUser.Roles.name;
                OrdersBtn.Visible = (role == "Администратор" || role == "Менеджер") && !_orderSelectionMode;
            }
            else
            {
                // гость может только просматривать каталог: корзина и заказы скрыты
                fioLabel.Visible = false;
                BinBtn.Visible = false;
                OrdersBtn.Visible = false;
            }

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string searchText = SeacrhTextBox.Text.Trim().ToLower();

            List<Products_import> products = Program.context.Products_import.ToList();

            // поиск по наименованию и назначению
            products = products.Where(p => p.Наименование_товара.ToLower().Contains(searchText)
                || p.Purpose.name.ToLower().Contains(searchText)).ToList();

            // категория
            if (FilterComboBox.Text != "" && FilterComboBox.Text != "Все категории")
            {
                products = products.Where(p => p.Categories.category_name == FilterComboBox.Text).ToList();
            }

            // сортировка по цене со скидкой, так как именно её видит пользователь
            if (SortComboBox.Text == "Цена по возрастанию")
                products = products.OrderBy(GetPrice).ToList();
            else if (SortComboBox.Text == "Цена по убыванию")
                products = products.OrderByDescending(GetPrice).ToList();
            else
                products = products.OrderBy(p => p.Наименование_товара).ToList();

            CatalogFlowLayout.Controls.Clear();

            foreach (Products_import prod in products)
            {
                CatalogFlowLayout.Controls.Add(CreateProductCard(prod));
            }
        }

        private void SeacrhTextBox_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void FilterComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void SortComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // Нажатие на карточку товара в каталоге
        private void Card_ProductClicked(object sender, EventArgs e)
        {
            BikeUserControl card = (BikeUserControl)sender;
            Products_import product = card.Product;

            if (_currentUser == null)
            {
                MessageBox.Show("Оформление заказа доступно только авторизованным пользователям. Закройте окно каталога и войдите в систему под своим логином.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (ProductForm productForm = new ProductForm(product))
            {
                if (productForm.ShowDialog(this) == DialogResult.OK)
                {
                    AddToCart(product, productForm.SelectedSize, productForm.SelectedQuantity);
                }
            }
        }

        // Цена товара: со скидкой 25%, если в прошлом месяце заказов на него не было
        private decimal GetPrice(Products_import product)
        {
            DateTime now = DateTime.Now;
            DateTime firstOfThisMonth = new DateTime(now.Year, now.Month, 1);
            DateTime firstOfPrevMonth = firstOfThisMonth.AddMonths(-1);

            bool hadOrders = product.Order_Items.Any(i => i.Orders_import.Дата_заказа >= firstOfPrevMonth
                && i.Orders_import.Дата_заказа < firstOfThisMonth);

            return hadOrders ? product.Цена : product.Цена * 0.75m;
        }

        // Добавление выбранного товара в корзину
        private void AddToCart(Products_import product, Sizes_import size, int quantity)
        {
            Stock_Items_import stock = Program.context.Stock_Items_import
                .FirstOrDefault(s => s.Наименование_товара == product.id && s.Размер_рамы == size.id);
            int available = stock == null ? 0 : stock.Количество_доступное_для_заказа;
            CartItem existing = _cart.FirstOrDefault(i => i.Product.id == product.id && i.Size.id == size.id);

            if (existing != null)
            {
                // если такая позиция уже в корзине, увеличиваем количество
                if (existing.Quantity + quantity > available)
                {
                    MessageBox.Show("В корзине уже " + existing.Quantity + " шт. товара «" + product.Наименование_товара + "» размера " + size.Размер_рамы +
                        ", а доступно для заказа " + available + " шт. Уменьшите количество или измените его в корзине.",
                        "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                existing.Quantity += quantity;
            }
            else
            {
                CartItem item = new CartItem();
                item.Product = product;
                item.Size = size;
                item.Quantity = quantity;
                item.Price = (int)GetPrice(product);
                _cart.Add(item);
            }

            MessageBox.Show("Товар «" + product.Наименование_товара + "» (размер " + size.Размер_рамы + ") в количестве " + quantity + " шт. добавлен в корзину.",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BinBtn_Click(object sender, EventArgs e)
        {
            if (_currentUser == null)
            {
                MessageBox.Show("Корзина доступна только авторизованным пользователям. Войдите в систему под своим логином.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста. Нажмите на товар в каталоге, выберите размер рамы и количество, затем нажмите «Добавить в заказ».",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (CartForm cartForm = new CartForm(_currentUser, _cart))
            {
                if (cartForm.ShowDialog(this) == DialogResult.OK)
                {
                    if (_orderSelectionMode)
                    {
                        // заказ оформлен из режима добавления заказа — возвращаемся в список заказов
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        // после оформления заказа обновляем количество товаров в каталоге
                        ApplyFilters();
                    }
                }
            }
        }

        private void OrdersBtn_Click(object sender, EventArgs e)
        {
            string role = _currentUser == null ? "" : _currentUser.Roles.name;

            if (role != "Администратор" && role != "Менеджер")
            {
                MessageBox.Show("Просмотр и управление заказами доступны только менеджеру и администратору.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OrdersForm ordersForm = new OrdersForm(_currentUser))
            {
                ordersForm.ShowDialog(this);
            }

            // в заказах могли измениться остатки товаров
            ApplyFilters();
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    // Позиция корзины до оформления заказа
    public class CartItem
    {
        public Products_import Product { get; set; }

        public Sizes_import Size { get; set; }

        public int Quantity { get; set; }

        public int Price { get; set; }

        public string ProductDisplay
        {
            get { return Product.Manufacter.manufacture_name + " | " + Product.Наименование_товара; }
        }

        public string SizeDisplay
        {
            get { return Size.Размер_рамы.ToString(); }
        }

        public int Sum
        {
            get { return Quantity * Price; }
        }
    }
}
