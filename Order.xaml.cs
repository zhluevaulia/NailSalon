using System.Windows;

namespace NailSalon
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class Order : Window
    {
        AppContext db;

        public Order()
        {
            InitializeComponent();
            db = new AppContext();
        }

        private void Button_reg_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(ComboBoxФИО.Text) &&
        !string.IsNullOrWhiteSpace(ComboBoxТелефон.Text) &&
        !string.IsNullOrWhiteSpace(ComboBoxДата.Text) &&
        !string.IsNullOrWhiteSpace(ComboBoxВремя.Text) &&
        !string.IsNullOrWhiteSpace(ComboBoxМастер.Text))
            {
                MessageBox.Show("Запись оформлена");

                Wellcome well = new Wellcome();
                well.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Проверьте, что все поля заполнены");
            }
        }

        private void Button_home_Click(object sender, RoutedEventArgs e)
        {
            if (RadioButton.IsChecked == true && !string.IsNullOrWhiteSpace(TextBoxAdres.Text))
            {
                MessageBox.Show("Оформлен выезд на дом. \nНе забудьте нажать кнопку записать");
            }
            else
            {
                MessageBox.Show("Вы забыли поставить флажок или ввести адрес");
            }
        }
        
    }
}
