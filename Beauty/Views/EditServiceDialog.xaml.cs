using System.Windows;
using Beauty.Data;
using Beauty.Models;
using System.Linq;

namespace Beauty.Views
{
    public partial class EditServiceDialog : Window
    {
        private BeautyContext? _context;
        private readonly int _serviceId;

        public EditServiceDialog(int serviceId)
        {
            InitializeComponent();
            _serviceId = serviceId;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new BeautyContext();
                var service = _context.Services.FirstOrDefault(s => s.Id == _serviceId);
                if (service != null)
                {
                    NameTextBox.Text = service.Name;
                    DescriptionTextBox.Text = service.Description;
                    PriceTextBox.Text = service.Price.ToString();
                    DurationTextBox.Text = service.DurationMinutes.ToString();
                }
                else
                {
                    MessageBox.Show("Услуга не найдена", "Ошибка");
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

                if (string.IsNullOrWhiteSpace(NameTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите название", "Предупреждение");
                    return;
                }

                if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price < 0)
                {
                    MessageBox.Show("Пожалуйста, введите корректную цену", "Предупреждение");
                    return;
                }

                if (!int.TryParse(DurationTextBox.Text, out int duration) || duration <= 0)
                {
                    MessageBox.Show("Пожалуйста, введите корректную длительность в минутах", "Предупреждение");
                    return;
                }

                var service = _context.Services.FirstOrDefault(s => s.Id == _serviceId);
                if (service != null)
                {
                    service.Name = NameTextBox.Text.Trim();
                    service.Description = DescriptionTextBox.Text.Trim();
                    service.Price = price;
                    service.DurationMinutes = duration;

                    await _context.SaveChangesAsync();

                    MessageBox.Show("Услуга обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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
