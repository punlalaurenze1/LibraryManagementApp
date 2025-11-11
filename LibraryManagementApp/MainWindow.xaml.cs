using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using LibraryManagementApp.View.Pages;

namespace LibraryManagementApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnDashboard_Click(object sender, RoutedEventArgs e)
        {
            Main.Content = new Dashboard();
        }

        private void btnBooks_Click(object sender, RoutedEventArgs e)
        {
            Main.Content = new Books();
        }

        private void btnUsers_Click(object sender, RoutedEventArgs e)
        {
            Main.Content = new Users();
        }

        private void btnCheckoutTracker_Click(object sender, RoutedEventArgs e)
        {
            Main.Content = new CheckoutTracker();
        }
    }
}