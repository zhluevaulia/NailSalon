using System.Windows;
using System.Windows.Input;

namespace NailSalon
{
    public partial class Wellcome : Window
    {
        public Wellcome()
        {
            InitializeComponent();

            if (!Session.IsAuthenticated)
            {
                MessageBox.Show("Ошибка авторизации");
                Application.Current.Shutdown();
                return;
            }
        }

        private void Button_client_Click(object sender, MouseButtonEventArgs e)
        {
            if (!Session.IsAdmin)
            {
                MessageBox.Show("Доступ запрещён. Только для администратора.");
                return;
            }
            Client client = new Client();
            client.Show();
            this.Hide();
        }

        private void Button_master_Click(object sender, MouseButtonEventArgs e)
        {
            if (!Session.IsAdmin)
            {
                MessageBox.Show("Доступ запрещён. Только для администратора.");
                return;
            }
            Master master = new Master();
            master.Show();
            this.Hide();
        }

        private void Button_main_Click(object sender, MouseButtonEventArgs e)
        {
            Main main = new Main();
            main.Show();
            this.Hide();
        }

        private void Button_materials_Click(object sender, MouseButtonEventArgs e)
        {
            if (!Session.IsAdmin)
            {
                MessageBox.Show("Доступ запрещён. Только для администратора.");
                return;
            }
            Materials materials = new Materials();
            materials.Show();
            this.Hide();
        }

        private void Button_time_Click(object sender, MouseButtonEventArgs e)
        {
            Timetable time = new Timetable();
            time.Show();
            this.Hide();
        }

        private void Button_logout_Click(object sender, RoutedEventArgs e)
        {
            Session.Logout();
            Login login = new Login();
            login.Show();
            this.Close();
        }
    }
}