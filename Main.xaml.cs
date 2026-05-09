using System.Windows;
using System.Windows.Input;

namespace NailSalon
{
    public partial class Main : Window
    {
        public Main()
        {
            InitializeComponent();
        }

        private void Button_Back_Click(object sender, RoutedEventArgs e)
        {
            Wellcome well = new Wellcome();
            well.Show();
            this.Hide();
        }

        private void Button_order_Click(object sender, MouseButtonEventArgs e)
        {
            Order order = new Order();
            order.SetService("Педикюр без покрытия");
            order.Show();
            this.Hide();
        }

        private void Button_orde_Click(object sender, MouseButtonEventArgs e)
        {
            Order order = new Order();
            order.SetService("Маникюр без покрытия");
            order.Show();
            this.Hide();
        }

        private void Button_ord_Click(object sender, MouseButtonEventArgs e)
        {
            Order order = new Order();
            order.SetService("Маникюр + гель лак");
            order.Show();
            this.Hide();
        }

        private void Button_or_Click(object sender, MouseButtonEventArgs e)
        {
            Order order = new Order();
            order.SetService("Френч/втирка");
            order.Show();
            this.Hide();
        }

        private void Button_o_Click(object sender, MouseButtonEventArgs e)
        {
            Order order = new Order();
            order.SetService("Педикюр + гель лак");
            order.Show();
            this.Hide();
        }

        private void Button_orders_Click(object sender, MouseButtonEventArgs e)
        {
            Order order = new Order();
            order.SetService("Наращивание");
            order.Show();
            this.Hide();
        }

        private void Button_orderss_Click(object sender, MouseButtonEventArgs e)
        {
            Order order = new Order();
            order.SetService("Снятие");
            order.Show();
            this.Hide();
        }

        private void Button_Ordersss_Click(object sender, MouseButtonEventArgs e)
        {
            Order order = new Order();
            order.SetService("Дизайн");
            order.Show();
            this.Hide();
        }
    }
}