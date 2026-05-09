using System;
using System.Data.SQLite;
using System.Windows;
using System.Windows.Controls;

namespace NailSalon
{
    public partial class Order : Window
    {
        private string выбраннаяУслуга;

        public Order()
        {
            InitializeComponent();
            выбраннаяУслуга = "Услуга не указана";
        }

        public void SetService(string serviceName)
        {
            выбраннаяУслуга = serviceName;
            TitleBlock.Text = "Запись на услугу: " + serviceName;
        }

        private void Calendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CalendarControl.SelectedDate.HasValue)
            {
                ComboBoxДата.Text = CalendarControl.SelectedDate.Value.ToString("dd.MM.yyyy");
            }
        }

        private void Button_Back_Click(object sender, RoutedEventArgs e)
        {
            Main main = new Main();
            main.Show();
            this.Hide();
        }

        private void Button_reg_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ComboBoxФИО.Text))
            {
                MessageBox.Show("Введите фамилию и имя клиента");
                return;
            }
            if (string.IsNullOrWhiteSpace(ComboBoxТелефон.Text))
            {
                MessageBox.Show("Введите телефон клиента");
                return;
            }
            if (string.IsNullOrWhiteSpace(ComboBoxДата.Text))
            {
                MessageBox.Show("Введите дату записи");
                return;
            }
            if (string.IsNullOrWhiteSpace(ComboBoxВремя.Text))
            {
                MessageBox.Show("Введите время записи");
                return;
            }
            if (string.IsNullOrWhiteSpace(ComboBoxМастер.Text))
            {
                MessageBox.Show("Выберите мастера");
                return;
            }

            DateTime дата;
            if (!DateTime.TryParse(ComboBoxДата.Text, out дата))
            {
                MessageBox.Show("Введите корректную дату (например, 25.12.2024)");
                return;
            }

            if (дата < DateTime.Today)
            {
                MessageBox.Show("Дата записи не может быть раньше сегодняшнего дня");
                return;
            }

            bool выезд = RadioButton.IsChecked == true;
            string адрес = выезд ? TextBoxAdres.Text : "";

            if (выезд && string.IsNullOrWhiteSpace(адрес))
            {
                MessageBox.Show("При выезде на дом введите адрес");
                return;
            }

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"INSERT INTO Записи (ФИО_клиента, Телефон, Услуга, Дата, Время, Мастер, Адрес_выезда, Выезд_на_дом)
                                VALUES (@fio, @phone, @service, @date, @time, @master, @address, @home)";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@fio", ComboBoxФИО.Text);
                    cmd.Parameters.AddWithValue("@phone", ComboBoxТелефон.Text);
                    cmd.Parameters.AddWithValue("@service", выбраннаяУслуга);
                    cmd.Parameters.AddWithValue("@date", дата.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@time", ComboBoxВремя.Text);
                    cmd.Parameters.AddWithValue("@master", ComboBoxМастер.Text);
                    cmd.Parameters.AddWithValue("@address", адрес);
                    cmd.Parameters.AddWithValue("@home", выезд ? 1 : 0);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Запись успешно сохранена!");
            Wellcome well = new Wellcome();
            well.Show();
            this.Hide();
        }

        private void Button_home_Click(object sender, RoutedEventArgs e)
        {
            if (RadioButton.IsChecked == true && !string.IsNullOrWhiteSpace(TextBoxAdres.Text))
            {
                MessageBox.Show("Оформлен выезд на дом. Не забудьте нажать кнопку ЗАПИСАТЬ");
            }
            else if (RadioButton.IsChecked == true && string.IsNullOrWhiteSpace(TextBoxAdres.Text))
            {
                MessageBox.Show("Введите адрес для выезда на дом");
            }
            else
            {
                MessageBox.Show("Выезд на дом не выбран. Запись будет в салоне");
            }
        }
    }
}