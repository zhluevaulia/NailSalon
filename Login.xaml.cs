using System.Data.SQLite;
using System.Windows;

namespace NailSalon
{
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM пользователи WHERE Логин = @login AND Пароль = @password";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var user = new Пользователь
                            {
                                ID = reader.GetInt32(0),
                                Логин = reader.GetString(1),
                                Пароль = reader.GetString(2),
                                Роль = reader.GetString(3),
                                СвязанныйID = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4)
                            };

                            Session.CurrentUser = user;
                            MessageBox.Show($"Добро пожаловать, {user.Логин}! Ваша роль: {user.Роль}");

                            Wellcome well = new Wellcome();
                            well.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль");
                        }
                    }
                }
            }
        }
    }
}