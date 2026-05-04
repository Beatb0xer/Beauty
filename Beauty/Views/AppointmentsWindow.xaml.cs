using System.Windows;
using System.Windows.Controls;
using Beauty.Data;
using Beauty.Models;
using Beauty.Services;

namespace Beauty.Views
{
    public partial class AppointmentsWindow : Window
    {
        private BeautyContext? _context;
        private AppointmentService? _appointmentService;
        private MasterService? _masterService;
        private List<Appointment> _allAppointments = new();

        public AppointmentsWindow()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new BeautyContext();
                _appointmentService = new AppointmentService(_context);
                _masterService = new MasterService(_context);

                // Load masters for filter
                var masters = await _masterService.GetAllMastersAsync();
                MasterFilterComboBox.ItemsSource = masters;

                await LoadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации: {ex.Message}", "Ошибка");
            }
        }

        private async Task LoadAppointments()
        {
            try
            {
                if (_appointmentService == null) return;

                var startDate = DatePickerFilter.SelectedDate ?? DateTime.Now.Date;
                var endDate = startDate.AddDays(1).AddTicks(-1);

                _allAppointments = await _appointmentService.GetAppointmentsAsync(startDate, endDate);

                // Apply master filter if selected
                var selectedMasterId = MasterFilterComboBox.SelectedValue as int?;
                if (selectedMasterId.HasValue && selectedMasterId.Value > 0)
                {
                    _allAppointments = _allAppointments.Where(a => a.MasterId == selectedMasterId.Value).ToList();
                }

                AppointmentsDataGrid.ItemsSource = _allAppointments;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке записей: {ex.Message}", "Ошибка");
            }
        }

        private void OnNewAppointmentClick(object sender, RoutedEventArgs e)
        {
            var dialog = new NewAppointmentDialog();
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                _ = LoadAppointments();
            }
        }

        private async void OnRefreshClick(object sender, RoutedEventArgs e)
        {
            await LoadAppointments();
        }

        private async void OnDateChanged(object sender, SelectionChangedEventArgs e)
        {
            await LoadAppointments();
        }

        private async void OnMasterFilterChanged(object sender, SelectionChangedEventArgs e)
        {
            await LoadAppointments();
        }

        private void OnViewScheduleClick(object sender, RoutedEventArgs e)
        {
            if (MasterFilterComboBox.SelectedItem is Master master)
            {
                MessageBox.Show(
                    $"Расписание для мастера: {master.FullName}\n\n" +
                    $"Специализация: {master.Specialization}\n" +
                    $"Статус: {(master.IsActive ? "Активен" : "Неактивен")}\n\n" +
                    $"Всего записей на выбранную дату: {_allAppointments.Count}",
                    "Расписание");
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите мастера", "Предупреждение");
            }
        }

        private async void OnCancelClick(object sender, RoutedEventArgs e)
        {
            if (AppointmentsDataGrid.SelectedItem is Appointment appointment)
            {
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите отменить запись?\n\n" +
                    $"Клиент: {appointment.Client?.FullName}\n" +
                    $"Услуга: {appointment.Service?.Name}\n" +
                    $"Дата: {appointment.AppointmentDateTime:G}",
                    "Подтверждение отмены",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_appointmentService == null) return;

                        var cancelled = await _appointmentService.CancelAppointmentAsync(appointment.Id);

                        if (cancelled)
                        {
                            MessageBox.Show("Запись успешно отменена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            await LoadAppointments();
                        }
                        else
                        {
                            MessageBox.Show("Не удалось отменить запись", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при отмене записи: {ex.Message}", "Ошибка");
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите запись для отмены", "Предупреждение");
            }
        }
    }
}
