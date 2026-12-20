using ExamBicycle.AppForms;
using ExamBicycle.AppModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExamBicycle
{
    public partial class RegistrationForm : Form
    {
        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void users_importBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.users_importBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.examTaskDataSet);

        }

        private void RegistrationForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "examTaskDataSet.Users_import". При необходимости она может быть перемещена или удалена.
            this.users_importTableAdapter.Fill(this.examTaskDataSet.Users_import);

        }

        private void StayGuestBtn_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            this.Hide();
            mainForm.ShowDialog();
            this.Show();
        }

        // Вход только по логину, пароль не нужен
        private void SignInBtn_Click(object sender, EventArgs e)
        {
            string login = логинTextBox.Text.Trim();

            if (login == "")
            {
                MessageBox.Show("Введите логин и нажмите «Войти». Если логина нет, можно продолжить как гость.",
                    "Вход в систему", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Users_import user = Program.context.Users_import.FirstOrDefault(u => u.Логин == login);

            if (user == null)
            {
                MessageBox.Show("Пользователь с логином «" + login + "» не найден. Проверьте написание логина и повторите ввод.",
                    "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MainForm mainForm = new MainForm(user);
            this.Hide();
            mainForm.ShowDialog();
            this.Show();
            логинTextBox.Clear();
        }
    }
}
