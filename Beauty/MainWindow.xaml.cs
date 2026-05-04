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
using Beauty.Views;

namespace Beauty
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

        // Appointments Tab
        private void AppointmentsButton_Click(object sender, RoutedEventArgs e)
        {
            var appointmentsWindow = new AppointmentsWindow();
            appointmentsWindow.Show();
        }

        // Clients Tab
        private void ClientsButton_Click(object sender, RoutedEventArgs e)
        {
            var clientsWindow = new ClientsWindow();
            clientsWindow.Show();
        }

        private void LoyaltyProgramButton_Click(object sender, RoutedEventArgs e)
        {
            var loyaltyDialog = new LoyaltyProgramDialog();
            loyaltyDialog.Show();
        }

        // Masters Tab
        private void MastersButton_Click(object sender, RoutedEventArgs e)
        {
            var mastersWindow = new MastersWindow();
            mastersWindow.Show();
        }

        // Services Tab
        private void ServicesButton_Click(object sender, RoutedEventArgs e)
        {
            var servicesWindow = new ServicesWindow();
            servicesWindow.Show();
        }

        // Inventory Tab
        private void InventoryButton_Click(object sender, RoutedEventArgs e)
        {
            var inventoryWindow = new InventoryWindow();
            inventoryWindow.Show();
        }

        private void TransactionHistoryButton_Click(object sender, RoutedEventArgs e)
        {
            var transactionWindow = new TransactionHistoryWindow();
            transactionWindow.Show();
        }

        // Payroll Tab
        private void PayrollButton_Click(object sender, RoutedEventArgs e)
        {
            var payrollWindow = new PayrollWindow();
            payrollWindow.Show();
        }

        // Reports Tab
        private void ReportsButton_Click(object sender, RoutedEventArgs e)
        {
            var reportsWindow = new ReportsWindow();
            reportsWindow.Show();
        }
    }
}