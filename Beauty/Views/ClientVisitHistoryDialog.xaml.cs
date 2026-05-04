using System.Windows;
using Beauty.Data;
using Beauty.Models;
using Microsoft.EntityFrameworkCore;

namespace Beauty.Views
{
    public partial class ClientVisitHistoryDialog : Window
    {
        private readonly Client _client;
        private BeautyContext? _context;

        public ClientVisitHistoryDialog(Client client)
        {
            InitializeComponent();
            _client = client;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientNameTextBlock.Text = _client.FullName;
                ClientPhoneTextBlock.Text = _client.PhoneNumber;
                ClientEmailTextBlock.Text = _client.Email;
                ClientLoyaltyPointsTextBlock.Text = _client.LoyaltyPoints.ToString();

                _context = new BeautyContext();
                await LoadVisitHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации: {ex.Message}", "Ошибка");
            }
        }

        private async Task LoadVisitHistory()
        {
            try
            {
                if (_context == null) return;

                // Load all appointments for this client
                var visits = await _context.Appointments
                    .Where(a => a.ClientId == _client.Id)
                    .Include(a => a.Master)
                    .Include(a => a.Service)
                    .OrderByDescending(a => a.AppointmentDateTime)
                    .ToListAsync();

                VisitsDataGrid.ItemsSource = visits;

                // Calculate statistics
                var completedVisits = visits.Count(a => a.Status == AppointmentStatus.Completed);
                var totalSpent = visits
                    .Where(a => a.Status == AppointmentStatus.Completed)
                    .Sum(a => a.TotalPrice);

                CompletedVisitsTextBlock.Text = completedVisits.ToString();
                TotalSpentTextBlock.Text = totalSpent.ToString("N2") + " ₽";

                if (visits.Any())
                {
                    var lastVisit = visits.FirstOrDefault(a => a.Status == AppointmentStatus.Completed);
                    LastVisitTextBlock.Text = lastVisit?.AppointmentDateTime.ToString("dd.MM.yyyy HH:mm") ?? "Нет визитов";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке истории: {ex.Message}", "Ошибка");
            }
        }

        private void OnCloseClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
