using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace NailSalon
{
    /// <summary>
    /// Логика взаимодействия для Client.xaml
    /// </summary>
    public partial class Client : Window
    {

        public Client()
        {
            InitializeComponent();
            AppContext db = new AppContext();
            List<клиенты> клиент = db.клиенты.ToList();
            ListOfClients.ItemsSource = клиент;
        }

        private void Button_edit_Click(object sender, RoutedEventArgs e)
        {
            EditingClient editingClient = new EditingClient();
            editingClient.Show();
            this.Hide();
        }

        private void Button_wel_Click(object sender, RoutedEventArgs e)
        {
            Wellcome well = new Wellcome();
            well.Show();
            this.Hide();
        }
    }
}
