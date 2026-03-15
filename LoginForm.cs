using System.Windows.Forms;

namespace dnevnik
{
    public partial class LoginForm : Form
    {
        public CurrentUser? CurrentUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object? sender, EventArgs e)
        {
            string login = loginTextBox.Text.Trim();
            string password = passwordTextBox.Text.Trim();

            CurrentUser = DbHelper.AuthenticateUser(login, password);

            if (CurrentUser != null)
            {
                // Логируем вход в систему
                DbHelper.LogAction(CurrentUser.Id, "Вход", $"Пользователь {CurrentUser.Имя} {CurrentUser.Фамилия} вошел в систему");
                
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CancelButton_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void PasswordTextBox_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                LoginButton_Click(sender, e);
            }
        }
    }
}