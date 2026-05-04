using System.Windows;
using Beauty.Data;
using Microsoft.EntityFrameworkCore;

namespace Beauty.Views
{
    public partial class AddLoyaltyPointsDialog : Window
    {
        private readonly int _clientId;
        private readonly string _clientName;
        private BeautyContext? _context;

        public AddLoyaltyPointsDialog(int clientId, string clientName)
        {
            InitializeComponent();
            _clientId = clientId;
            _clientName = clientName;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ClientNameTextBlock.Text = _clientName;
        }

        private async void OnAddClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(PointsTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите количество баллов", "Предупреждение");
                    return;
                }

                if (!int.TryParse(PointsTextBox.Text, out int points) || points <= 0)
                {
                    MessageBox.Show("Пожалуйста, введите положительное число", "Предупреждение");
                    return;
                }

                _context = new BeautyContext();
                var client = await _context.Clients.FindAsync(_clientId);
                
                if (client == null)
                {
                    MessageBox.Show("Клиент не найден", "Ошибка");
                    return;
                }

                var reason = ReasonTextBox.Text.Trim();
                client.LoyaltyPoints += points;
                await _context.SaveChangesAsync();

                MessageBox.Show(
                    $"Баллы успешно начислены!\n\n" +
                    $"Клиент: {client.FullName}\n" +
                    $"Начислено баллов: {points}\n" +
                    $"Причина: {(string.IsNullOrEmpty(reason) ? "Не указана" : reason)}\n" +
                    $"Новый баланс: {client.LoyaltyPoints}",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при начислении баллов: {ex.Message}", "Ошибка");
            }
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
