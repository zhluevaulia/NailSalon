using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Windows;

namespace NailSalon
{
    public partial class Materials : Window
    {
        private List<материалы> allMaterials;

        public Materials()
        {
            InitializeComponent();
            LoadMaterials();
        }

        private void LoadMaterials()
        {
            allMaterials = new List<материалы>();
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM материалы";
                using (var cmd = new SQLiteCommand(query, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        allMaterials.Add(new материалы
                        {
                            ID = reader.GetInt32(0),
                            маркировка = reader.GetString(1),
                            цена = reader.GetString(2),
                            годен_до = reader.GetString(3),
                            цена_за_использование = reader.GetString(4)
                        });
                    }
                }
            }
            ListViewMaterials.ItemsSource = allMaterials;
        }

        // Поиск по маркировке
        private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            string searchText = SearchBox.Text.Trim().ToLower();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                ListViewMaterials.ItemsSource = allMaterials;
            }
            else
            {
                var filtered = allMaterials.Where(m => m.маркировка.ToLower().Contains(searchText)).ToList();
                ListViewMaterials.ItemsSource = filtered;
            }
        }

        // Выбор материала в списке
        private материалы selectedMaterial;

        private void ListViewMaterials_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            selectedMaterial = ListViewMaterials.SelectedItem as материалы;
        }

        // Списание материала
        private void DeleteMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (selectedMaterial == null)
            {
                MessageBox.Show("Выберите материал для списания");
                return;
            }

            var result = MessageBox.Show($"Списать материал \"{selectedMaterial.маркировка}\"?",
                                          "Подтверждение", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "DELETE FROM материалы WHERE ID = @id";
                    using (var cmd = new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedMaterial.ID);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Материал списан");
                LoadMaterials();
                SearchBox.Text = "";
                selectedMaterial = null;
            }
        }

        private void Button_reg_Click(object sender, RoutedEventArgs e)
        {
            string маркировка = TextBoxМаркировка.Text.Trim();
            string цена = TextBoxЦена.Text.Trim();
            string годен_до = TextBoxГоденДо.Text.Trim();
            string цена_за_использование = TextBoxЦенаЗаИспользование.Text.Trim();

            if (string.IsNullOrWhiteSpace(маркировка))
            {
                MessageBox.Show("Введите маркировку материала");
                return;
            }

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"INSERT INTO материалы (маркировка, цена, годен_до, цена_за_использование)
                                VALUES (@mark, @price, @exp, @usePrice)";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@mark", маркировка);
                    cmd.Parameters.AddWithValue("@price", цена);
                    cmd.Parameters.AddWithValue("@exp", годен_до);
                    cmd.Parameters.AddWithValue("@usePrice", цена_за_использование);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Материал принят");
            TextBoxМаркировка.Text = "";
            TextBoxЦена.Text = "";
            TextBoxГоденДо.Text = "";
            TextBoxЦенаЗаИспользование.Text = "";
            LoadMaterials();
        }

        private void Button_Back_Click(object sender, RoutedEventArgs e)
        {
            Wellcome well = new Wellcome();
            well.Show();
            this.Hide();
        }
    }
}