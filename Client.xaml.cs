using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows;

namespace NailSalon
{
    public partial class Client : Window
    {
        public Client()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            var clients = new List<клиенты>();
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM клиенты";
                using (var cmd = new SQLiteCommand(query, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var client = new клиенты
                        {
                            ID = reader.GetInt32(0),
                            ФИО = reader.GetString(1),
                            телефон = reader.GetString(2)
                        };

                        if (!reader.IsDBNull(4)) client.Email = reader.GetString(4);
                        if (!reader.IsDBNull(8)) client.Скидка = (decimal)reader.GetDouble(8);

                        clients.Add(client);
                    }
                }
            }
            ListOfClients.ItemsSource = clients;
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

        private void Button_Back_Click(object sender, RoutedEventArgs e)
        {
            Wellcome well = new Wellcome();
            well.Show();
            this.Hide();
        }
    }
}