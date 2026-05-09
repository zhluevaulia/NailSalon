using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace NailSalon
{
    /// <summary>
    /// Логика взаимодействия для Materials.xaml
    /// </summary>
    public partial class Materials : Window
    {
        AppContext db;

        public Materials()
        {
            InitializeComponent();
            db = new AppContext();
            List<материалы> материал = db.материалы.ToList();
            ListViewMaterials.ItemsSource = материал;
        }

        private void Button_reg_Click(object sender, RoutedEventArgs e)
        {
            string маркировка = TextBoxМаркировка.Text.Trim();
            string цена = TextBoxЦена.Text.Trim();
            string годен_до = TextBoxГоденДо.Text.Trim();
            string цена_за_использование = TextBoxЦенаЗаИспользование.Text.Trim();

            материалы материал = new материалы(маркировка, цена, годен_до, цена_за_использование);

            db.материалы.Add(материал);
            db.SaveChanges();

            MessageBox.Show("Материал принят");
        }

        private void Button_Well_Click(object sender, RoutedEventArgs e)
        {
            Wellcome well = new Wellcome();
            well.Show();
            this.Hide();
        }

        private void ListViewMaterials_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }
    }
}
