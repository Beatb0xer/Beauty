using System.Windows;
using Beauty.Data;
using Beauty.Services;
using Beauty.Models;
using Microsoft.EntityFrameworkCore;

namespace Beauty.Views
{
    public partial class NewAppointmentDialog : Window
    {
        private BeautyContext? _context;
        private AppointmentService? _appointmentService;
        private ClientService? _clientService;
        private MasterService? _masterService;

        public NewAppointmentDialog()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Initialize database context and services
                _context = new BeautyContext();
                _appointmentService = new AppointmentService(_context);
                _clientService = new ClientService(_context);
                _masterService = new MasterService(_context);

                // Load clients
                var clients = await _clientService.GetAllClientsAsync();
                ClientComboBox.ItemsSource = clients;

                // Load masters
                var masters = await _masterService.GetAllMastersAsync();
                MasterComboBox.ItemsSource = masters;

                // Load services
                var services = await _context.Services.ToListAsync();
                ServiceComboBox.ItemsSource = services;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}\n\nStackTrace: {ex.StackTrace}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void OnCreateClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_appointmentService == null || _context == null)
                {
                    MessageBox.Show("Сервис не инициализирован", "Ошибка");
                    return;
                }

                // Validate selection
                if (ClientComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите клиента", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (MasterComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите мастера", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (ServiceComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите услугу", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (DatePicker.SelectedDate == null)
                {
                    MessageBox.Show("Пожалуйста, выберите дату", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (TimeComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите время", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Get selected values
                var clientId = (int)ClientComboBox.SelectedValue;
                var masterId = (int)MasterComboBox.SelectedValue;
                var serviceId = (int)ServiceComboBox.SelectedValue;
                var appointmentDate = DatePicker.SelectedDate.Value.Date;
                var timeString = TimeComboBox.SelectedItem.ToString();

                if (!TimeSpan.TryParse(timeString, out var time))
                {
                    MessageBox.Show("Некорректный формат времени", "Ошибка");
                    return;
                }

                var appointmentDateTime = appointmentDate.Add(time);

                // Create appointment
                await _appointmentService.CreateAppointmentAsync(clientId, masterId, serviceId, appointmentDateTime);

                MessageBox.Show("Запись создана успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании записи: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
