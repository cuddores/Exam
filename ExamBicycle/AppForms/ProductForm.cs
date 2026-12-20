using ExamBicycle.AppModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ExamBicycle.AppForms
{
    public partial class ProductForm : Form
    {
        private Products_import _product;

        // Выбранные пользователем размер рамы и количество
        public Sizes_import SelectedSize { get; private set; }

        public int SelectedQuantity { get; private set; }

        public ProductForm()
        {
            InitializeComponent();
        }

        public ProductForm(Products_import product) : this()
        {
            _product = product;
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            if (_product == null)
                return;

            string imagesDir = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName, "Resources", "Images");
            string imagePath = Path.Combine(imagesDir, (_product.Изображение ?? "").Trim());

            if (string.IsNullOrWhiteSpace(_product.Изображение) || !File.Exists(imagePath))
                imagePath = Path.Combine(imagesDir, "picture.png");

            if (File.Exists(imagePath))
            {
                using (var img = Image.FromFile(imagePath))
                    ProductPictureBox.Image = new Bitmap(img);
            }

            NameLabel.Text = _product.Наименование_товара;
            ManufacturerLabel.Text = "Производство: " + _product.Manufacter.manufacture_name;
            CategoryLabel.Text = "Категория: " + _product.Categories.category_name;
            PurposeLabel.Text = "Назначение: " + _product.Purpose.name;
            DescriptionLabel.Text = _product.Описание;

            // цена со скидкой 25%, если в прошлом месяце заказов на товар не было
            DateTime now = DateTime.Now;
            DateTime firstOfThisMonth = new DateTime(now.Year, now.Month, 1);
            DateTime firstOfPrevMonth = firstOfThisMonth.AddMonths(-1);

            bool hadOrders = _product.Order_Items.Any(i => i.Orders_import.Дата_заказа >= firstOfPrevMonth
                && i.Orders_import.Дата_заказа < firstOfThisMonth);

            decimal price = hadOrders ? _product.Цена : _product.Цена * 0.75m;
            PriceLabel.Text = "Цена: " + price.ToString("N0") + " ₽" + (hadOrders ? "" : " (скидка 25%)");

            // все размеры рамы данной модели, которые есть в таблице наличия
            List<Stock_Items_import> stocks = Program.context.Stock_Items_import
                .Include(s => s.Sizes_import)
                .Where(s => s.Наименование_товара == _product.id)
                .OrderBy(s => s.Sizes_import.Размер_рамы)
                .ToList();

            SizeRangeLabel.Text = "Размерный ряд рам: " + string.Join(", ", stocks.Select(s => s.Sizes_import.Размер_рамы));

            // для заказа доступны только размеры с положительным остатком
            List<Sizes_import> availableSizes = stocks
                .Where(s => s.Количество_доступное_для_заказа > 0)
                .Select(s => s.Sizes_import)
                .ToList();

            if (availableSizes.Count == 0)
            {
                SizeComboBox.Enabled = false;
                QuantityNumericUpDown.Enabled = false;
                AddBtn.Enabled = false;
                AvailableLabel.Text = "Нет доступных для заказа размеров";
            }
            else
            {
                SizeComboBox.DataSource = availableSizes;
                SizeComboBox.DisplayMember = "Размер_рамы";
                SizeComboBox.ValueMember = "id";
                UpdateAvailable();
            }
        }

        // Доступное для заказа количество товара указанного размера
        private int GetAvailable(int productId, int sizeId)
        {
            Stock_Items_import stock = Program.context.Stock_Items_import
                .FirstOrDefault(s => s.Наименование_товара == productId && s.Размер_рамы == sizeId);

            return stock == null ? 0 : stock.Количество_доступное_для_заказа;
        }

        private void UpdateAvailable()
        {
            Sizes_import size = SizeComboBox.SelectedItem as Sizes_import;

            if (size == null)
            {
                AvailableLabel.Text = "";
                AddBtn.Enabled = false;
                return;
            }

            int available = GetAvailable(_product.id, size.id);
            AvailableLabel.Text = "Доступно для заказа: " + available + " шт.";

            QuantityNumericUpDown.Maximum = available;

            if (QuantityNumericUpDown.Value > available)
                QuantityNumericUpDown.Value = available;

            if (QuantityNumericUpDown.Value < 1 && available >= 1)
                QuantityNumericUpDown.Value = 1;

            AddBtn.Enabled = available > 0;
        }

        private void SizeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_product != null)
                UpdateAvailable();
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            Sizes_import size = SizeComboBox.SelectedItem as Sizes_import;

            if (size == null)
            {
                MessageBox.Show("Выберите размер рамы из выпадающего списка.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int available = GetAvailable(_product.id, size.id);
            int quantity = (int)QuantityNumericUpDown.Value;

            if (quantity < 1)
            {
                MessageBox.Show("Количество должно быть не меньше 1 шт.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (quantity > available)
            {
                MessageBox.Show("Для размера рамы " + size.Размер_рамы + " доступно для заказа только " + available + " шт. Уменьшите количество.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                UpdateAvailable();
                return;
            }

            SelectedSize = size;
            SelectedQuantity = quantity;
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
