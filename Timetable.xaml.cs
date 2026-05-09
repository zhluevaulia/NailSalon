using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows;
using System.Windows.Controls;

namespace NailSalon
{
    public partial class Timetable : Window
    {
        public Timetable()
        {
            InitializeComponent();
            LoadAllOrders();
            DatePicker.SelectedDate = DateTime.Today;
        }

        private void LoadAllOrders()
        {
            var orders = new List<Записи>();
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Записи ORDER BY Дата, Время";
                using (var cmd = new SQLiteCommand(query, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new Записи
                        {
                            ID = reader.GetInt32(0),
                            ФИО_клиента = reader.GetString(1),
                            Телефон = reader.GetString(2),
                            Услуга = reader.GetString(3),
                            Дата = DateTime.Parse(reader.GetString(4)),
                            Время = reader.GetString(5),
                            Мастер = reader.GetString(6),
                            Адрес_выезда = reader.IsDBNull(7) ? "" : reader.GetString(7),
                            Выезд_на_дом = reader.GetInt32(8) == 1
                        });
                    }
                }
            }
            AllOrdersList.ItemsSource = orders;
        }

        private void LoadOrdersByDate(DateTime date)
        {
            var orders = new List<Записи>();
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Записи WHERE Дата = @date ORDER BY Время";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@date", date.ToString("yyyy-MM-dd"));
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new Записи
                            {
                                ID = reader.GetInt32(0),
                                ФИО_клиента = reader.GetString(1),
                                Телефон = reader.GetString(2),
                                Услуга = reader.GetString(3),
                                Дата = DateTime.Parse(reader.GetString(4)),
                                Время = reader.GetString(5),
                                Мастер = reader.GetString(6),
                                Адрес_выезда = reader.IsDBNull(7) ? "" : reader.GetString(7),
                                Выезд_на_дом = reader.GetInt32(8) == 1
                            });
                        }
                    }
                }
            }
            OrdersByDateList.ItemsSource = orders;
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DatePicker.SelectedDate.HasValue)
            {
                LoadOrdersByDate(DatePicker.SelectedDate.Value);
            }
        }

        private void DeleteSelectedOrder(object sender, RoutedEventArgs e)
        {
            var selectedOrder = OrdersByDateList.SelectedItem as Записи;
            if (selectedOrder == null)
            {
                MessageBox.Show("Выберите запись для отмены");
                return;
            }

            var result = MessageBox.Show($"Отменить запись {selectedOrder.Услуга} для {selectedOrder.ФИО_клиента}?", "Подтверждение", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "DELETE FROM Записи WHERE ID = @id";
                    using (var cmd = new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedOrder.ID);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadAllOrders();
                if (DatePicker.SelectedDate.HasValue)
                {
                    LoadOrdersByDate(DatePicker.SelectedDate.Value);
                }
                MessageBox.Show("Запись отменена");
            }
        }

        private void Button_Back_Click(object sender, RoutedEventArgs e)
        {
            Wellcome well = new Wellcome();
            well.Show();
            this.Hide();
        }
    }
}