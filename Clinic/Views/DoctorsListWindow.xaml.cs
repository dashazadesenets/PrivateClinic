using System;
using System.Windows;
using PrivateClinic.Models;

namespace PrivateClinic.Views
{
    public partial class DoctorsListWindow : Window
    {
        public DoctorsListWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            // Створюємо вікно з правильним регістром назви класу
            LoginWindow loginWin = new LoginWindow();
            loginWin.Owner = this;
            loginWin.ShowDialog();
        }
    }
}