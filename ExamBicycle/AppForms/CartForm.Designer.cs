namespace ExamBicycle.AppForms
{
    partial class CartForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle bodyCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle priceCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sumCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CartForm));
            this.TitleLabel = new System.Windows.Forms.Label();
            this.CartDataGridView = new System.Windows.Forms.DataGridView();
            this.ProductColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SizeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QuantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PriceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SumColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QuantityLabel = new System.Windows.Forms.Label();
            this.QuantityNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.ChangeQuantityBtn = new System.Windows.Forms.Button();
            this.RemoveItemBtn = new System.Windows.Forms.Button();
            this.TotalLabel = new System.Windows.Forms.Label();
            this.ClientLabel = new System.Windows.Forms.Label();
            this.ClientComboBox = new System.Windows.Forms.ComboBox();
            this.ConfirmOrderBtn = new System.Windows.Forms.Button();
            this.BackBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.CartDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.QuantityNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // TitleLabel
            // 
            this.TitleLabel.AutoSize = true;
            this.TitleLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.TitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(74)))), ((int)(((byte)(94)))));
            this.TitleLabel.Location = new System.Drawing.Point(20, 15);
            this.TitleLabel.Name = "TitleLabel";
            this.TitleLabel.Size = new System.Drawing.Size(116, 32);
            this.TitleLabel.TabIndex = 0;
            this.TitleLabel.Text = "Корзина";
            // 
            // CartDataGridView
            // 
            this.CartDataGridView.AllowUserToAddRows = false;
            this.CartDataGridView.AllowUserToDeleteRows = false;
            this.CartDataGridView.AllowUserToResizeRows = false;
            this.CartDataGridView.AutoGenerateColumns = false;
            this.CartDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.CartDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.CartDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            headerCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerCellStyle.BackColor = System.Drawing.Color.White;
            headerCellStyle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            headerCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(74)))), ((int)(((byte)(94)))));
            headerCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(106)))), ((int)(((byte)(44)))));
            headerCellStyle.SelectionForeColor = System.Drawing.Color.White;
            headerCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.CartDataGridView.ColumnHeadersDefaultCellStyle = headerCellStyle;
            this.CartDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.CartDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ProductColumn,
            this.SizeColumn,
            this.QuantityColumn,
            this.PriceColumn,
            this.SumColumn});
            bodyCellStyle.BackColor = System.Drawing.Color.White;
            bodyCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(74)))), ((int)(((byte)(94)))));
            bodyCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(106)))), ((int)(((byte)(44)))));
            bodyCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.CartDataGridView.DefaultCellStyle = bodyCellStyle;
            this.CartDataGridView.EnableHeadersVisualStyles = false;
            this.CartDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(74)))), ((int)(((byte)(94)))));
            this.CartDataGridView.Location = new System.Drawing.Point(20, 60);
            this.CartDataGridView.MultiSelect = false;
            this.CartDataGridView.Name = "CartDataGridView";
            this.CartDataGridView.ReadOnly = true;
            this.CartDataGridView.RowHeadersVisible = false;
            this.CartDataGridView.RowTemplate.Height = 30;
            this.CartDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.CartDataGridView.Size = new System.Drawing.Size(940, 290);
            this.CartDataGridView.TabIndex = 1;
            this.CartDataGridView.SelectionChanged += new System.EventHandler(this.CartDataGridView_SelectionChanged);
            // 
            // ProductColumn
            // 
            this.ProductColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ProductColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ProductColumn.FillWeight = 45F;
            this.ProductColumn.HeaderText = "Товар";
            this.ProductColumn.MinimumWidth = 150;
            this.ProductColumn.Name = "ProductColumn";
            this.ProductColumn.ReadOnly = true;
            // 
            // SizeColumn
            // 
            this.SizeColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.SizeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.SizeColumn.HeaderText = "Размер рамы";
            this.SizeColumn.Name = "SizeColumn";
            this.SizeColumn.ReadOnly = true;
            this.SizeColumn.Width = 120;
            // 
            // QuantityColumn
            // 
            this.QuantityColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.QuantityColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.QuantityColumn.HeaderText = "Количество";
            this.QuantityColumn.Name = "QuantityColumn";
            this.QuantityColumn.ReadOnly = true;
            this.QuantityColumn.Width = 110;
            // 
            // PriceColumn
            // 
            this.PriceColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.PriceColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            priceCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            priceCellStyle.Format = "N0";
            this.PriceColumn.DefaultCellStyle = priceCellStyle;
            this.PriceColumn.HeaderText = "Цена за ед., ₽";
            this.PriceColumn.Name = "PriceColumn";
            this.PriceColumn.ReadOnly = true;
            this.PriceColumn.Width = 150;
            // 
            // SumColumn
            // 
            this.SumColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.SumColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            sumCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            sumCellStyle.Format = "N0";
            this.SumColumn.DefaultCellStyle = sumCellStyle;
            this.SumColumn.HeaderText = "Сумма, ₽";
            this.SumColumn.Name = "SumColumn";
            this.SumColumn.ReadOnly = true;
            this.SumColumn.Width = 150;
            // 
            // QuantityLabel
            // 
            this.QuantityLabel.AutoSize = true;
            this.QuantityLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.QuantityLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(74)))), ((int)(((byte)(94)))));
            this.QuantityLabel.Location = new System.Drawing.Point(20, 372);
            this.QuantityLabel.Name = "QuantityLabel";
            this.QuantityLabel.Size = new System.Drawing.Size(100, 21);
            this.QuantityLabel.TabIndex = 2;
            this.QuantityLabel.Text = "Количество:";
            // 
            // QuantityNumericUpDown
            // 
            this.QuantityNumericUpDown.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.QuantityNumericUpDown.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(74)))), ((int)(((byte)(94)))));
            this.QuantityNumericUpDown.Location = new System.Drawing.Point(150, 368);
            this.QuantityNumericUpDown.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.QuantityNumericUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.QuantityNumericUpDown.Name = "QuantityNumericUpDown";
            this.QuantityNumericUpDown.Size = new System.Drawing.Size(80, 29);
            this.QuantityNumericUpDown.TabIndex = 3;
            this.QuantityNumericUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // ChangeQuantityBtn
            // 
            this.ChangeQuantityBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(106)))), ((int)(((byte)(44)))));
            this.ChangeQuantityBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ChangeQuantityBtn.ForeColor = System.Drawing.Color.White;
            this.ChangeQuantityBtn.Location = new System.Drawing.Point(245, 364);
            this.ChangeQuantityBtn.Name = "ChangeQuantityBtn";
            this.ChangeQuantityBtn.Size = new System.Drawing.Size(210, 38);
            this.ChangeQuantityBtn.TabIndex = 4;
            this.ChangeQuantityBtn.Text = "Изменить количество";
            this.ChangeQuantityBtn.UseVisualStyleBackColor = false;
            this.ChangeQuantityBtn.Click += new System.EventHandler(this.ChangeQuantityBtn_Click);
            // 
            // RemoveItemBtn
            // 
            this.RemoveItemBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(106)))), ((int)(((byte)(44)))));
            this.RemoveItemBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.RemoveItemBtn.ForeColor = System.Drawing.Color.White;
            this.RemoveItemBtn.Location = new System.Drawing.Point(470, 364);
            this.RemoveItemBtn.Name = "RemoveItemBtn";
            this.RemoveItemBtn.Size = new System.Drawing.Size(190, 38);
            this.RemoveItemBtn.TabIndex = 5;
            this.RemoveItemBtn.Text = "Удалить позицию";
            this.RemoveItemBtn.UseVisualStyleBackColor = false;
            this.RemoveItemBtn.Click += new System.EventHandler(this.RemoveItemBtn_Click);
            // 
            // TotalLabel
            // 
            this.TotalLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.TotalLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(74)))), ((int)(((byte)(94)))));
            this.TotalLabel.Location = new System.Drawing.Point(680, 370);
            this.TotalLabel.Name = "TotalLabel";
            this.TotalLabel.Size = new System.Drawing.Size(280, 30);
            this.TotalLabel.TabIndex = 6;
            this.TotalLabel.Text = "Итого: 0 ₽";
            this.TotalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ClientLabel
            // 
            this.ClientLabel.AutoSize = true;
            this.ClientLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ClientLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(74)))), ((int)(((byte)(94)))));
            this.ClientLabel.Location = new System.Drawing.Point(20, 429);
            this.ClientLabel.Name = "ClientLabel";
            this.ClientLabel.Size = new System.Drawing.Size(70, 21);
            this.ClientLabel.TabIndex = 7;
            this.ClientLabel.Text = "Клиент:";
            // 
            // ClientComboBox
            // 
            this.ClientComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ClientComboBox.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ClientComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(74)))), ((int)(((byte)(94)))));
            this.ClientComboBox.FormattingEnabled = true;
            this.ClientComboBox.Location = new System.Drawing.Point(130, 425);
            this.ClientComboBox.Name = "ClientComboBox";
            this.ClientComboBox.Size = new System.Drawing.Size(360, 29);
            this.ClientComboBox.TabIndex = 8;
            // 
            // ConfirmOrderBtn
            // 
            this.ConfirmOrderBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(106)))), ((int)(((byte)(44)))));
            this.ConfirmOrderBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ConfirmOrderBtn.ForeColor = System.Drawing.Color.White;
            this.ConfirmOrderBtn.Location = new System.Drawing.Point(620, 500);
            this.ConfirmOrderBtn.Name = "ConfirmOrderBtn";
            this.ConfirmOrderBtn.Size = new System.Drawing.Size(200, 40);
            this.ConfirmOrderBtn.TabIndex = 9;
            this.ConfirmOrderBtn.Text = "Оформить заказ";
            this.ConfirmOrderBtn.UseVisualStyleBackColor = false;
            this.ConfirmOrderBtn.Click += new System.EventHandler(this.ConfirmOrderBtn_Click);
            // 
            // BackBtn
            // 
            this.BackBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(106)))), ((int)(((byte)(44)))));
            this.BackBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.BackBtn.ForeColor = System.Drawing.Color.White;
            this.BackBtn.Location = new System.Drawing.Point(835, 500);
            this.BackBtn.Name = "BackBtn";
            this.BackBtn.Size = new System.Drawing.Size(125, 40);
            this.BackBtn.TabIndex = 10;
            this.BackBtn.Text = "Назад";
            this.BackBtn.UseVisualStyleBackColor = false;
            this.BackBtn.Click += new System.EventHandler(this.BackBtn_Click);
            // 
            // CartForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(980, 560);
            this.Controls.Add(this.BackBtn);
            this.Controls.Add(this.ConfirmOrderBtn);
            this.Controls.Add(this.ClientComboBox);
            this.Controls.Add(this.ClientLabel);
            this.Controls.Add(this.TotalLabel);
            this.Controls.Add(this.RemoveItemBtn);
            this.Controls.Add(this.ChangeQuantityBtn);
            this.Controls.Add(this.QuantityNumericUpDown);
            this.Controls.Add(this.QuantityLabel);
            this.Controls.Add(this.CartDataGridView);
            this.Controls.Add(this.TitleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(74)))), ((int)(((byte)(94)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CartForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Вело Мир - Корзина";
            this.Load += new System.EventHandler(this.CartForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CartDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.QuantityNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label TitleLabel;
        private System.Windows.Forms.DataGridView CartDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn SizeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn QuantityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn PriceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn SumColumn;
        private System.Windows.Forms.Label QuantityLabel;
        private System.Windows.Forms.NumericUpDown QuantityNumericUpDown;
        private System.Windows.Forms.Button ChangeQuantityBtn;
        private System.Windows.Forms.Button RemoveItemBtn;
        private System.Windows.Forms.Label TotalLabel;
        private System.Windows.Forms.Label ClientLabel;
        private System.Windows.Forms.ComboBox ClientComboBox;
        private System.Windows.Forms.Button ConfirmOrderBtn;
        private System.Windows.Forms.Button BackBtn;
    }
}
