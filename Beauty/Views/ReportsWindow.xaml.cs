using System.Windows;
using Beauty.Data;
using Beauty.Models;
using Microsoft.EntityFrameworkCore;

namespace Beauty.Views
{
    public partial class ReportsWindow : Window
    {
        private BeautyContext? _context;

        public ReportsWindow()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new BeautyContext();
                await LoadReports();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации: {ex.Message}", "Ошибка");
            }
        }

        private async Task LoadReports()
        {
            try
            {
                if (_context == null) return;

                // Load all appointments first, then filter in memory
                var allAppointments = await _context.Appointments
                    .Include(a => a.Master)
                    .Include(a => a.Service)
                    .ToListAsync();

                // Filter completed appointments
                var completedAppointments = allAppointments
                    .Where(a => a.Status == AppointmentStatus.Completed)
                    .ToList();

                // Load master productivity report
                var masterStats = completedAppointments
                    .GroupBy(a => new { a.MasterId, MasterName = a.Master?.FullName })
                    .Select(g => new
                    {
                        MasterName = g.Key.MasterName ?? "Unknown",
                        TotalAppointments = g.Count(),
                        TotalRevenue = g.Sum(a => a.TotalPrice)
                    })
                    .OrderByDescending(m => m.TotalRevenue)
                    .ToList();

                MasterReportsDataGrid.ItemsSource = masterStats;

                // Load popular services report
                var serviceStats = completedAppointments
                    .GroupBy(a => new { a.ServiceId, ServiceName = a.Service?.Name })
                    .Select(g => new
                    {
                        ServiceName = g.Key.ServiceName ?? "Unknown",
                        TimesOrdered = g.Count(),
                        TotalRevenue = g.Sum(a => a.TotalPrice)
                    })
                    .OrderByDescending(s => s.TimesOrdered)
                    .ToList();

                ServicesReportsDataGrid.ItemsSource = serviceStats;

                // Load income report
                var today = DateTime.Now.Date;
                var monthStart = new DateTime(today.Year, today.Month, 1);
                var monthEnd = monthStart.AddMonths(1).AddTicks(-1);

                var incomeStats = completedAppointments
                    .Where(a => a.AppointmentDateTime >= monthStart &&
                                a.AppointmentDateTime <= monthEnd)
                    .GroupBy(a => a.AppointmentDateTime.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        DateString = g.Key.ToString("dd.MM.yyyy"),
                        TotalIncome = g.Sum(a => a.TotalPrice),
                        AppointmentCount = g.Count()
                    })
                    .OrderBy(i => i.Date)
                    .ToList();

                IncomeReportsDataGrid.ItemsSource = incomeStats;

                // Summary
                int totalCount = completedAppointments.Count;
                decimal avgCheck = totalCount > 0 ? completedAppointments.Average(a => a.TotalPrice) : 0;
                int uniqueClients = completedAppointments.Select(a => a.ClientId).Distinct().Count();

                TotalAppointmentsTextBlock.Text = totalCount.ToString();
                AverageCheckTextBlock.Text = avgCheck.ToString("N2") + " ₽";
                UniqueClientsTextBlock.Text = uniqueClients.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке отчетов: {ex.Message}", "Ошибка");
            }
        }
    }
}
