using System.Windows;
using Beauty.Data;
using Beauty.Models;

namespace Beauty.Views
{
    public partial class AddServiceDialog : Window
    {
        private BeautyContext? _context;

        public AddServiceDialog()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new BeautyContext();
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

                if (string.IsNullOrWhiteSpace(NameTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите название услуги", "Предупреждение");
                    return;
                }

                if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Пожалуйста, введите правильную цену", "Предупреждение");
                    return;
                }

                if (!int.TryParse(DurationTextBox.Text, out int duration) || duration <= 0)
                {
                    MessageBox.Show("Пожалуйста, введите правильную длительность", "Предупреждение");
                    return;
                }

                var service = new Service
                {
                    Name = NameTextBox.Text.Trim(),
                    Description = DescriptionTextBox.Text.Trim(),
                    Price = price,
                    DurationMinutes = duration
                };

                _context.Services.Add(service);
                await _context.SaveChangesAsync();

                MessageBox.Show("Услуга успешно добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении услуги: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
