using System.Windows;
using Beauty.Data;
using Beauty.Models;
using System.Linq;

namespace Beauty.Views
{
    public partial class EditClientDialog : Window
    {
        private BeautyContext? _context;
        private readonly int _clientId;

        public EditClientDialog(int clientId)
        {
            InitializeComponent();
            _clientId = clientId;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new BeautyContext();
                var client = _context.Clients.FirstOrDefault(c => c.Id == _clientId);
                if (client != null)
                {
                    FirstNameTextBox.Text = client.FirstName;
                    LastNameTextBox.Text = client.LastName;
                    PhoneTextBox.Text = client.PhoneNumber;
                    EmailTextBox.Text = client.Email;
                    NotesTextBox.Text = client.Notes;
                }
                else
                {
                    MessageBox.Show("Клиент не найден", "Ошибка");
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации: {ex.Message}", "Ошибка");
            }
        }

        private async void OnSaveClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_context == null) return;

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

                var client = _context.Clients.FirstOrDefault(c => c.Id == _clientId);
                if (client != null)
                {
                    client.FirstName = FirstNameTextBox.Text.Trim();
                    client.LastName = LastNameTextBox.Text.Trim();
                    client.PhoneNumber = PhoneTextBox.Text.Trim();
                    client.Email = EmailTextBox.Text.Trim();
                    client.Notes = NotesTextBox.Text.Trim();

                    await _context.SaveChangesAsync();

                    MessageBox.Show("Данные клиента обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
