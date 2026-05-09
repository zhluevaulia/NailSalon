using System.Windows;

namespace NailSalon
{
    /// <summary>
    /// Логика взаимодействия для Wellcome.xaml
    /// </summary>
    public partial class Wellcome : Window
    {
        public Wellcome()
        {
            InitializeComponent();
        }

        private void Button_client_Click(object sender, RoutedEventArgs e)
        {
            Client client = new Client();
            client.Show();
            this.Hide();
        }

        private void Button_master_Click(object sender, RoutedEventArgs e)
        {
            Master master = new Master();
            master.Show();
            this.Hide();
        }

        private void Button_main_Click(object sender, RoutedEventArgs e)
        {
            Main main = new Main();
            main.Show();
            this.Hide();
        }

        private void Button_materials_Click(object sender, RoutedEventArgs e)
        {
            Materials materials = new Materials();
            materials.Show();
            this.Hide();
        }

        private void Button_time_Click(object sender, RoutedEventArgs e)
        {
            Timetable time = new Timetable();
            time.Show();
            this.Hide();
        }
    }
}
