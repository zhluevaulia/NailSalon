using System;
using System.Data.SQLite;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace NailSalon
{
    public partial class EditingMaster : Window
    {
        public EditingMaster()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ClearAllFields();
            DatePickerДатаТрудоустройства.SelectedDate = DateTime.Today;
        }

        private void ClearAllFields()
        {
            TextBoxФИО.Text = "";
            TextBoxтелефон.Text = "";
            TextBoxСпециализация.Text = "";
            TextBoxСтаж.Text = "";
            TextBoxГрафик.Text = "";
            TextBoxРейтинг.Text = "";
            DatePickerДатаТрудоустройства.SelectedDate = DateTime.Today;

            TextBoxФИО.ToolTip = "";
            TextBoxФИО.Background = Brushes.Transparent;
            TextBoxтелефон.ToolTip = "";
            TextBoxтелефон.Background = Brushes.Transparent;
        }

        private void TextBoxФИО_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(c => char.IsLetter(c) || c == ' ' || c == '-');
        }

        private void TextBoxтелефон_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (e.Text.Length > 0)
            {
                e.Handled = !char.IsDigit(e.Text[0]) && e.Text[0] != '+' && e.Text[0] != ' '
                            && e.Text[0] != '(' && e.Text[0] != ')' && e.Text[0] != '-';
            }
        }

        private void Button_Back_Click(object sender, RoutedEventArgs e)
        {
            Master master = new Master();
            master.Show();
            this.Close();
        }

        private void SavePerson_Click(object sender, RoutedEventArgs e)
        {
            string фио = TextBoxФИО.Text.Trim();
            string телефон = TextBoxтелефон.Text.Trim();

            bool isValid = true;

            // Проверка ФИО
            if (string.IsNullOrWhiteSpace(фио) || фио.Length < 2 || фио.Length > 50 ||
                !фио.All(c => char.IsLetter(c) || c == ' ' || c == '-'))
            {
                TextBoxФИО.ToolTip = "ФИО должно содержать только буквы, пробелы и дефис (2-50 символов)";
                TextBoxФИО.Background = Brushes.DarkRed;
                isValid = false;
            }
            else
            {
                TextBoxФИО.ToolTip = "";
                TextBoxФИО.Background = Brushes.Transparent;
            }

            // Проверка телефона
            string digitsOnly = new string(телефон.Where(c => char.IsDigit(c)).ToArray());
            if (string.IsNullOrWhiteSpace(телефон) || digitsOnly.Length != 11)
            {
                TextBoxтелефон.ToolTip = "Введите корректный номер телефона (11 цифр)";
                TextBoxтелефон.Background = Brushes.DarkRed;
                isValid = false;
            }
            else
            {
                TextBoxтелефон.ToolTip = "";
                TextBoxтелефон.Background = Brushes.Transparent;
                телефон = $"+{digitsOnly[0]} ({digitsOnly.Substring(1, 3)}) {digitsOnly.Substring(4, 3)}-{digitsOnly.Substring(7, 2)}-{digitsOnly.Substring(9, 2)}";
                TextBoxтелефон.Text = телефон;
            }

            if (!isValid) return;

            // Сбор дополнительных данных
            string специализация = TextBoxСпециализация.Text.Trim();
            int стаж = 0;
            int.TryParse(TextBoxСтаж.Text.Trim(), out стаж);
            DateTime? датаТрудоустройства = DatePickerДатаТрудоустройства.SelectedDate;
            string график = TextBoxГрафик.Text.Trim();
            decimal рейтинг = 0;
            decimal.TryParse(TextBoxРейтинг.Text.Trim(), out рейтинг);

            // Сохранение в базу
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"
                    INSERT INTO мастера (ФИО, телефон, Специализация, Стаж, ДатаТрудоустройства, ГрафикРаботы, Рейтинг)
                    VALUES (@fio, @phone, @spec, @exp, @workDate, @schedule, @rating)";

                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@fio", фио);
                    cmd.Parameters.AddWithValue("@phone", телефон);
                    cmd.Parameters.AddWithValue("@spec", string.IsNullOrWhiteSpace(специализация) ? (object)DBNull.Value : специализация);
                    cmd.Parameters.AddWithValue("@exp", стаж);
                    cmd.Parameters.AddWithValue("@workDate", датаТрудоустройства.HasValue ? датаТрудоустройства.Value.ToString("yyyy-MM-dd") : (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@schedule", string.IsNullOrWhiteSpace(график) ? (object)DBNull.Value : график);
                    cmd.Parameters.AddWithValue("@rating", рейтинг);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Мастер добавлен!");
            ClearAllFields();
            Master master = new Master();
            master.Show();
            this.Close();
        }
    }
}