using System.Windows;
using Beauty.Data;
using Beauty.Models;
using Microsoft.EntityFrameworkCore;

namespace Beauty.Views
{
    public partial class LoyaltyProgramDialog : Window
    {
        private BeautyContext? _context;
        private List<Client> _clients = new();

        public LoyaltyProgramDialog()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new BeautyContext();
                await LoadLoyaltyData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации: {ex.Message}", "Ошибка");
            }
        }

        private async Task LoadLoyaltyData()
        {
            try
            {
                if (_context == null) return;

                // Load clients sorted by loyalty points
                _clients = await _context.Clients
                    .Include(c => c.Appointments)
                    .OrderByDescending(c => c.LoyaltyPoints)
                    .ToListAsync();

                // Create loyalty summary
                var loyaltySummary = _clients.Select(c => new LoyaltyItem
                {
                    ClientId = c.Id,
                    ClientName = c.FullName,
                    LoyaltyPoints = c.LoyaltyPoints,
                    VisitCount = c.Appointments.Count(a => a.Status == AppointmentStatus.Completed),
                    TotalSpent = c.Appointments
                        .Where(a => a.Status == AppointmentStatus.Completed)
                        .Sum(a => a.TotalPrice),
                    PointsPercentage = c.LoyaltyPoints / 10  // 1 point = 10 rubles approximately
                }).ToList();

                LoyaltyDataGrid.ItemsSource = loyaltySummary;

                // Calculate statistics
                var totalPoints = _clients.Sum(c => c.LoyaltyPoints);
                var avgPoints = _clients.Count > 0 ? _clients.Average(c => c.LoyaltyPoints) : 0;

                TotalPointsTextBlock.Text = totalPoints.ToString();
                AveragePointsTextBlock.Text = avgPoints.ToString("N0");
                TotalClientsTextBlock.Text = _clients.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных лояльности: {ex.Message}", "Ошибка");
            }
        }

        private async void OnAddPointsClick(object sender, RoutedEventArgs e)
        {
            if (LoyaltyDataGrid.SelectedItem is LoyaltyItem item)
            {
                var pointsDialog = new AddLoyaltyPointsDialog(item.ClientId, item.ClientName ?? "");
                if (pointsDialog.ShowDialog() == true)
                {
                    await LoadLoyaltyData();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите клиента", "Предупреждение");
            }
        }

        private async void OnRedeemPointsClick(object sender, RoutedEventArgs e)
        {
            if (LoyaltyDataGrid.SelectedItem is LoyaltyItem item)
            {
                if (item.LoyaltyPoints < 100)
                {
                    MessageBox.Show("У клиента недостаточно баллов для обмена (минимум 100)", "Предупреждение");
                    return;
                }

                var redeemDialog = new RedeemLoyaltyPointsDialog(item.ClientId, item.ClientName ?? "", item.LoyaltyPoints);
                if (redeemDialog.ShowDialog() == true)
                {
                    await LoadLoyaltyData();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите клиента", "Предупреждение");
            }
        }

        private void OnRefreshClick(object sender, RoutedEventArgs e)
        {
            _ = LoadLoyaltyData();
        }

        private void OnCloseClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private class LoyaltyItem
        {
            public int ClientId { get; set; }
            public string? ClientName { get; set; }
            public int LoyaltyPoints { get; set; }
            public int VisitCount { get; set; }
            public decimal TotalSpent { get; set; }
            public double PointsPercentage { get; set; }
        }
    }
}
