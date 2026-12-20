using ExamBicycle.AppForms;
using ExamBicycle.AppModels;
using ExamBicycle.CustomUserControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ExamBicycle.CustomUserControl
{
    public partial class BikeUserControl : UserControl
    {
        private Products_import _products;

        // Событие нажатия на карточку товара (по любому элементу карточки)
        public event EventHandler ProductClicked;

        public Products_import Product
        {
            get { return _products; }
        }

        public BikeUserControl()
        {
            InitializeComponent();

            this.Click += BikeUserControl_Click;
            this.Cursor = Cursors.Hand;

            foreach (Control control in this.Controls)
            {
                control.Click += BikeUserControl_Click;
                control.Cursor = Cursors.Hand;
            }
        }

        private void BikeUserControl_Click(object sender, EventArgs e)
        {
            if (ProductClicked != null)
                ProductClicked(this, EventArgs.Empty);
        }

        public BikeUserControl(Products_import product) : this()
        {
            _products = product;
            FillFields();
        }

        private void FillFields()
        {
            string imagesDir = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName, "Resources", "Images");
            string imagePath = Path.Combine(imagesDir, (_products.Изображение ?? "").Trim());

            if (string.IsNullOrWhiteSpace(_products.Изображение) || !File.Exists(imagePath))
                imagePath = Path.Combine(imagesDir, "picture.png");

            if (File.Exists(imagePath))
            {
                using (var img = Image.FromFile(imagePath))
                    pictureBox1.Image = new Bitmap(img);
            }

            FactoryNameLabel.Text = _products.Manufacter.manufacture_name.ToString() + " | " + _products.Наименование_товара.ToString();
            CategoryLabel.Text = "Категория: " + _products.Categories.category_name.ToString();
            PurposeLabel.Text = "Назначение: " + _products.Purpose.name.ToString();

            DateTime now = DateTime.Now;
            DateTime firstOfThisMonth = new DateTime(now.Year, now.Month, 1);
            DateTime firstOfPrevMonth = firstOfThisMonth.AddMonths(-1);

            bool hadOrdersLastMonth = false;

            foreach (Order_Items item in _products.Order_Items)
            {
                DateTime orderDate = item.Orders_import.Дата_заказа;

                if (orderDate >= firstOfPrevMonth && orderDate < firstOfThisMonth)
                {
                    hadOrdersLastMonth = true;
                    break;
                }
            }

            decimal price = _products.Цена;

            if (!hadOrdersLastMonth)
            {
                price = price * 0.75m;
                PriceLabel.Text = "Цена: " + price.ToString("N0") + " ₽ (скидка 25%)";
            }
            else
            {
                PriceLabel.Text = "Цена: " + price.ToString("N0") + " ₽";
            }

            int quantity = _products.Stock_Items_import.Sum(s => s.Количество_доступное_для_заказа);
            if (quantity > 5)
            {
                AmountLabel.Text = "В наличии: много";
            }
            else
            {
                AmountLabel.Text = "В наличии: мало";
            }
            

            if (quantity <= 3)
            {
                this.BackColor = ColorTranslator.FromHtml("#FFB6B6");
            }
            else
            {
                this.BackColor = ColorTranslator.FromHtml("#FFFFFF");
            }
        }
    }
}
