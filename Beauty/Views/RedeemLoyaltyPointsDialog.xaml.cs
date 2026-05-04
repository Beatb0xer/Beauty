using System.Windows;
using Beauty.Data;
using Microsoft.EntityFrameworkCore;

namespace Beauty.Views
{
    public partial class RedeemLoyaltyPointsDialog : Window
    {
        private readonly int _clientId;
        private readonly string _clientName;
        private readonly int _currentPoints;
        private BeautyContext? _context;

        public RedeemLoyaltyPointsDialog(int clientId, string clientName, int currentPoints)
        {
            InitializeComponent();
            _clientId = clientId;
            _clientName = clientName;
            _currentPoints = currentPoints;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ClientNameTextBlock.Text = _clientName;
            CurrentPointsTextBlock.Text = _currentPoints.ToString();
            MaxRedeemTextBlock.Text = (_currentPoints / 100).ToString(); // 100 points = 1 discount coupon
        }

        private async void OnRedeemClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(RedeemPointsTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите количество баллов для обмена", "Предупреждение");
                    return;
                }

                if (!int.TryParse(RedeemPointsTextBox.Text, out int pointsToRedeem) || pointsToRedeem <= 0)
                {
                    MessageBox.Show("Пожалуйста, введите положительное число", "Предупреждение");
                    return;
                }

                if (pointsToRedeem > _currentPoints)
                {
                    MessageBox.Show($"Недостаточно баллов. Доступно: {_currentPoints}", "Предупреждение");
                    return;
                }

                if (pointsToRedeem % 100 != 0)
                {
                    MessageBox.Show("Баллы обмениваются партиями по 100 баллов", "Предупреждение");
                    return;
                }

                _context = new BeautyContext();
                var client = await _context.Clients.FindAsync(_clientId);
                
                if (client == null)
                {
                    MessageBox.Show("Клиент не найден", "Ошибка");
                    return;
                }

                int couponsReceived = pointsToRedeem / 100;
                var reason = ReasonTextBox.Text.Trim();
                client.LoyaltyPoints -= pointsToRedeem;
                await _context.SaveChangesAsync();

                MessageBox.Show(
                    $"Обмен успешно выполнен!\n\n" +
                    $"Клиент: {client.FullName}\n" +
                    $"Обменено баллов: {pointsToRedeem}\n" +
                    $"Получено купонов: {couponsReceived} x 100₽\n" +
                    $"Новый баланс: {client.LoyaltyPoints} баллов",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обмене баллов: {ex.Message}", "Ошибка");
            }
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void OnPointsChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (int.TryParse(RedeemPointsTextBox.Text, out int points))
            {
                int coupons = points / 100;
                CouponsTextBlock.Text = coupons.ToString();
                DiscountTextBlock.Text = (coupons * 100).ToString("N2") + " ₽";
            }
            else
            {
                CouponsTextBlock.Text = "0";
                DiscountTextBlock.Text = "0 ₽";
            }
        }
    }
}
