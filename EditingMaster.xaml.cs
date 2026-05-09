using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace NailSalon
{
    /// <summary>
    /// Логика взаимодействия для EditingMaster.xaml
    /// </summary>
    public partial class EditingMaster : Window
    {
        AppContext db;

        public EditingMaster()
        {
            InitializeComponent();
            db = new AppContext();
        }

        private void TextBoxФИО_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextLettersOnly(e.Text);
        }
        private bool IsTextLettersOnly(string text)
        {
            return text.All(c => Char.IsLetter(c));
        }

        private void Button_reg_Click(object sender, RoutedEventArgs e)
        {
            string фио = TextBoxФИО.Text.Trim();
            string Телефон = TextBoxтелефон.Text.Trim();

            if (!фио.All(c => Char.IsLetter(c) || Char.IsWhiteSpace(c)))
            {
                TextBoxФИО.ToolTip = "ФИО должно содержать только буквы и пробелы.";
                TextBoxФИО.Background = Brushes.DarkRed;
            }
            else
            {
                TextBoxФИО.ToolTip = "";
                TextBoxФИО.Background = Brushes.Transparent;

                мастера мастер = new мастера(фио, Телефон);

                db.мастера.Add(мастер);
                db.SaveChanges();

                MessageBox.Show("Мастер добавлен");

                Master master = new Master();
                master.Show();
                this.Hide();
            }
        }
    }

}
