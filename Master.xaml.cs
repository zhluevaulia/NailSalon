using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace NailSalon
{
    /// <summary>
    /// Логика взаимодействия для Master.xaml
    /// </summary>
    public partial class Master : Window
    {
        public Master()
        {
            InitializeComponent();
            AppContext db = new AppContext();
            List<мастера> мастер = db.мастера.ToList();
            ListOfMaster.ItemsSource = мастер;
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
    }
}
