using System;
using System.Windows;
using PrivateClinic.Models;

namespace PrivateClinic.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            // Пока заглушка для авторизации
            string login = TxtLogin.Text;
            string password = TxtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Будь ласка, введіть логін та пароль!");
                return;
            }

            // Логика проверки (админ или пациент) будет здесь позже
            MessageBox.Show($"Вітаємо, {login}!");
            this.Close();
        }
    }
}