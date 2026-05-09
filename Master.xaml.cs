using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows;

namespace NailSalon
{
    public partial class Master : Window
    {
        public Master()
        {
            InitializeComponent();
            LoadMasters();
        }

        private void LoadMasters()
        {
            var masters = new List<мастера>();
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM мастера";
                using (var cmd = new SQLiteCommand(query, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var master = new мастера
                        {
                            ID = reader.GetInt32(0),
                            ФИО = reader.GetString(1),
                            телефон = reader.GetString(2)
                        };

                        if (!reader.IsDBNull(3)) master.Специализация = reader.GetString(3);
                        if (!reader.IsDBNull(4)) master.Стаж = reader.GetInt32(4);
                        if (!reader.IsDBNull(7)) master.Рейтинг = (decimal)reader.GetDouble(7);

                        masters.Add(master);
                    }
                }
            }
            ListOfMaster.ItemsSource = masters;
        }

        private void Button_edit_Click(object sender, RoutedEventArgs e)
        {
            EditingMaster editingMaster = new EditingMaster();
            editingMaster.Show();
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