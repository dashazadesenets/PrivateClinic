using System.Windows;
using PrivateClinic.Views; // Обязательно добавь это, чтобы проект видел папку Views

namespace PrivateClinic
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Подключаем обработчик события для кнопки
            BtnPatientLogin.Click += BtnPatientLogin_Click;
        }

        private void BtnPatientLogin_Click(object sender, RoutedEventArgs e)
        {
            // 1. Создаем объект нового окна
            DoctorsListWindow doctorsWindow = new DoctorsListWindow();

            // 2. Показываем его
            doctorsWindow.Show();

            // 3. Закрываем текущее окно приветствия
            this.Close();
        }
    }
}