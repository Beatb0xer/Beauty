using System.Windows;
using Beauty.Data;
using Beauty.Models;
using Beauty.Services;

namespace Beauty.Views
{
    public partial class AddClientDialog : Window
    {
        private BeautyContext? _context;
        private ClientService? _clientService;

        public AddClientDialog()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new BeautyContext();
                _clientService = new ClientService(_context);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации: {ex.Message}", "Ошибка");
            }
        }

        private async void OnAddClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_context == null)
                {
                    MessageBox.Show("Контекст БД не инициализирован", "Ошибка");
                    return;
                }

                if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите имя", "Предупреждение");
                    return;
                }

                if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите фамилию", "Предупреждение");
                    return;
                }

                var client = new Client
                {
                    FirstName = FirstNameTextBox.Text.Trim(),
                    LastName = LastNameTextBox.Text.Trim(),
                    PhoneNumber = PhoneTextBox.Text.Trim(),
                    Email = EmailTextBox.Text.Trim(),
                    Notes = NotesTextBox.Text.Trim(),
                    RegistrationDate = DateTime.Now,
                    LoyaltyPoints = 0
                };

                _context.Clients.Add(client);
                await _context.SaveChangesAsync();

                MessageBox.Show("Клиент успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении клиента: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
