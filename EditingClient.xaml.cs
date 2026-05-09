using System;
using System.Data.SQLite;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace NailSalon
{
    public partial class EditingClient : Window
    {
        public EditingClient()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ClearAllFields();
        }

        private void ClearAllFields()
        {
            TextBoxФИО.Text = "";
            TextBoxтелефон.Text = "";
            DatePickerДатаРождения.SelectedDate = null;
            TextBoxEmail.Text = "";
            TextBoxАдрес.Text = "";
            TextBoxСкидка.Text = "";
            TextBoxКомментарии.Text = "";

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
            Client client = new Client();
            client.Show();
            this.Close();
        }

        private void SavePerson_Click(object sender, RoutedEventArgs e)
        {
            string фио = TextBoxФИО.Text.Trim();
            string телефон = TextBoxтелефон.Text.Trim();

            bool isValid = true;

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

            DateTime? датаРождения = DatePickerДатаРождения.SelectedDate;
            string email = TextBoxEmail.Text.Trim();
            string адрес = TextBoxАдрес.Text.Trim();
            decimal скидка = 0;
            decimal.TryParse(TextBoxСкидка.Text.Trim(), out скидка);
            string комментарии = TextBoxКомментарии.Text.Trim();

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"INSERT INTO клиенты (ФИО, телефон, ДатаРождения, Email, Адрес, ДатаПервойЗаписи, КоличествоПосещений, Скидка, Комментарии)
                                VALUES (@fio, @phone, @birth, @email, @address, @firstDate, @visits, @discount, @comments)";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@fio", фио);
                    cmd.Parameters.AddWithValue("@phone", телефон);
                    cmd.Parameters.AddWithValue("@birth", датаРождения.HasValue ? датаРождения.Value.ToString("yyyy-MM-dd") : (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
                    cmd.Parameters.AddWithValue("@address", string.IsNullOrWhiteSpace(адрес) ? (object)DBNull.Value : адрес);
                    cmd.Parameters.AddWithValue("@firstDate", DateTime.Today.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@visits", 0);
                    cmd.Parameters.AddWithValue("@discount", скидка);
                    cmd.Parameters.AddWithValue("@comments", string.IsNullOrWhiteSpace(комментарии) ? (object)DBNull.Value : комментарии);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Клиент добавлен!");
            ClearAllFields();
            Client client = new Client();
            client.Show();
            this.Close();
        }
    }
}