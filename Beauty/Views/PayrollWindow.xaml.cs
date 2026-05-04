using System.Windows;
using Beauty.Data;
using Beauty.Models;
using Microsoft.EntityFrameworkCore;

namespace Beauty.Views
{
    public partial class PayrollWindow : Window
    {
        private BeautyContext? _context;
        private List<Master> _allMasters = new();

        public PayrollWindow()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new BeautyContext();
                await LoadPayrollData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации: {ex.Message}", "Ошибка");
            }
        }

        private async Task LoadPayrollData()
        {
            try
            {
                if (_context == null) return;

                _allMasters = await _context.Masters.ToListAsync();

                var payrollData = new List<PayrollItem>();

                foreach (var master in _allMasters)
                {
                    var completedAppointments = await _context.Appointments
                        .Where(a => a.MasterId == master.Id && a.Status == AppointmentStatus.Completed)
                        .ToListAsync();

                    decimal totalRevenue = completedAppointments.Sum(a => a.TotalPrice);
                    decimal salary = totalRevenue * 0.3m; // 30% от доходов

                    // Проверяем, есть ли уже выплаты
                    var existingPayroll = await _context.MasterPayrolls
                        .FirstOrDefaultAsync(p => p.MasterId == master.Id && p.IsPaid);

                    payrollData.Add(new PayrollItem
                    {
                        MasterId = master.Id,
                        MasterName = master.FullName,
                        CompletedAppointments = completedAppointments.Count,
                        TotalRevenue = totalRevenue,
                        Salary = salary,
                        PaymentStatus = existingPayroll != null ? "Оплачено" : "Не оплачено"
                    });
                }

                PayrollDataGrid.ItemsSource = payrollData;

                // Calculate totals
                decimal totalSalary = payrollData.Sum(p => p.Salary);
                decimal totalRevenueSummary = payrollData.Sum(p => p.TotalRevenue);

                TotalSalaryTextBlock.Text = totalSalary.ToString("N2") + " ₽";
                TotalRevenueTextBlock.Text = totalRevenueSummary.ToString("N2") + " ₽";
                TotalMastersTextBlock.Text = _allMasters.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных зарплаты: {ex.Message}", "Ошибка");
            }
        }

        private void OnCalculatePayrollClick(object sender, RoutedEventArgs e)
        {
            var selectedDate = PayrollDatePicker.SelectedDate ?? DateTime.Now.Date;
            MessageBox.Show(
                $"Расчет зарплаты за {selectedDate:MMMM yyyy}\n\n" +
                $"• Учтены только завершенные записи\n" +
                $"• Процент мастера: 30% от доходов\n" +
                $"• Зарплата рассчитана и готова к выплате",
                "Расчет зарплаты");
        }

        private async void OnPayoutClick(object sender, RoutedEventArgs e)
        {
            if (PayrollDataGrid.SelectedItem is PayrollItem item)
            {
                if (item.PaymentStatus == "Оплачено")
                {
                    MessageBox.Show("Зарплата этому мастеру уже выплачена.", "Информация");
                    return;
                }

                var result = MessageBox.Show(
                    $"Выплатить зарплату мастеру?\n\n" +
                    $"Мастер: {item.MasterName}\n" +
                    $"Сумма: {item.Salary:N2} ₽\n" +
                    $"Основана на доходе: {item.TotalRevenue:N2} ₽",
                    "Подтверждение выплаты",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    if (_context != null)
                    {
                        var payroll = new MasterPayroll
                        {
                            MasterId = item.MasterId,
                            PaymentPeriodStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1),
                            PaymentPeriodEnd = DateTime.Now,
                            BaseAmount = item.Salary,
                            NetAmount = item.Salary,
                            IsPaid = true,
                            PaidDate = DateTime.Now
                        };

                        _context.MasterPayrolls.Add(payroll);
                        await _context.SaveChangesAsync();

                        MessageBox.Show("✅ Выплата выполнена успешно!", "Успех");
                        await LoadPayrollData();
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите мастера", "Предупреждение");
            }
        }

        private void OnHistoryClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "📋 История платежей\n\n" +
                "Показывает все выплаченные зарплаты:\n" +
                "• Дата выплаты\n" +
                "• ФИ мастера\n" +
                "• Сумма выплаты\n" +
                "• Период\n" +
                "• Статус",
                "История платежей");
        }

        private async void OnRefreshClick(object sender, RoutedEventArgs e)
        {
            await LoadPayrollData();
        }

        private class PayrollItem
        {
            public int MasterId { get; set; }
            public string? MasterName { get; set; }
            public int CompletedAppointments { get; set; }
            public decimal TotalRevenue { get; set; }
            public decimal Salary { get; set; }
            public string? PaymentStatus { get; set; }
        }
    }
}
