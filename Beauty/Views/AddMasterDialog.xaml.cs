using System.Windows;
using Beauty.Data;
using Beauty.Models;

namespace Beauty.Views
{
    public partial class AddMasterDialog : Window
    {
        private BeautyContext? _context;

        public AddMasterDialog()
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

                if (string.IsNullOrWhiteSpace(SpecializationTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите специализацию", "Предупреждение");
                    return;
                }

                var master = new Master
                {
                    FirstName = FirstNameTextBox.Text.Trim(),
                    LastName = LastNameTextBox.Text.Trim(),
                    PhoneNumber = PhoneTextBox.Text.Trim(),
                    Email = EmailTextBox.Text.Trim(),
                    Specialization = SpecializationTextBox.Text.Trim(),
                    IsActive = true,
                    HireDate = DateTime.Now
                };

                _context.Masters.Add(master);
                await _context.SaveChangesAsync();

                MessageBox.Show("Мастер успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении мастера: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
