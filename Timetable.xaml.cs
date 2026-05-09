using System.Windows;

namespace NailSalon
{
    /// <summary>
    /// Логика взаимодействия для Timetable.xaml
    /// </summary>
    public partial class Timetable : Window
    {
        public Timetable()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Wellcome well = new Wellcome();
            well.Show();
            this.Hide();
        }
    }
}
