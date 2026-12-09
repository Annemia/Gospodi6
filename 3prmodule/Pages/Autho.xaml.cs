
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using _3prmodule.Services;

namespace _3prmodule.Pages
{
    public partial class Autho : Page
    {
        private bool captchaRequired = false;

        public Autho()
        {
            InitializeComponent();
            ClearFields();
        }
        private void ClearFields()
        {
            txtbLogin.Clear();
            pswbPassword.Clear();
            txtboxCaptcha.Clear();

            txtBlockCaptcha.Text = "";
            txtBlockTimer.Text = "";

            txtBlockCaptcha.Visibility = Visibility.Collapsed;
            txtboxCaptcha.Visibility = Visibility.Collapsed;
            txtBlockTimer.Visibility = Visibility.Collapsed;

            captchaRequired = false;
        }
        private void GenerateCaptcha()
        {
            captchaRequired = true;

            txtboxCaptcha.Clear();

            txtBlockCaptcha.Text =
                CaptchaGenerator.GenerateCaptchaText(6);

            txtBlockCaptcha.TextDecorations =
                TextDecorations.Strikethrough;

            txtBlockCaptcha.Visibility = Visibility.Visible;
            txtboxCaptcha.Visibility = Visibility.Visible;
        }
        private void btnEnterGuests_Click(
            object sender, RoutedEventArgs e)
        {
            ClearFields();
            NavigationService.Navigate(new Client(null));
        }
        private void btnEnter_Click(
            object sender, RoutedEventArgs e)
        {
            string enteredLogin = txtbLogin.Text.Trim();
            string enteredPassword = pswbPassword.Password;

            if (string.IsNullOrWhiteSpace(enteredLogin) ||
                string.IsNullOrEmpty(enteredPassword))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }
            if (captchaRequired &&
                txtboxCaptcha.Text != txtBlockCaptcha.Text)
            {
                MessageBox.Show("Неверная капча!");

                pswbPassword.Clear();
                GenerateCaptcha();
                return;
            }

            try
            {
                string hashedPassword =
                    Hash.HashPassword(enteredPassword);

                var user = Helper.GetContext().Users
                    .FirstOrDefault(x =>
                        x.Login == enteredLogin &&
                        x.Password == hashedPassword);

                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль!");

                    pswbPassword.Clear();
                    GenerateCaptcha();
                    return;
                }

                LoadPage(user.Role);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        private void LoadPage(string role)
        {
            Page page;

            switch (role.Trim())
            {
                case "Администратор":
                    page = new Admin();
                    break;

                case "Менеджер":
                    page = new Manager();
                    break;

                case "Клиент":
                    page = new Client(null);
                    break;

                default:
                    MessageBox.Show("Неизвестная роль!");
                    return;
            }

            MessageBox.Show("Вы вошли как: " + role);

            ClearFields();
            NavigationService.Navigate(page);
        }
    }
}
