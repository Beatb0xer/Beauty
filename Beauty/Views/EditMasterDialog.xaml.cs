using System.Windows;
using Beauty.Data;
using Beauty.Models;
using System.Linq;

namespace Beauty.Views
{
    public partial class EditMasterDialog : Window
    {
        private BeautyContext? _context;
        private readonly int _masterId;

        public EditMasterDialog(int masterId)
        {
            InitializeComponent();
            _masterId = masterId;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new BeautyContext();
                var master = _context.Masters.FirstOrDefault(m => m.Id == _masterId);
                if (master != null)
                {
                    FirstNameTextBox.Text = master.FirstName;
                    LastNameTextBox.Text = master.LastName;
                    PhoneTextBox.Text = master.PhoneNumber;
                    EmailTextBox.Text = master.Email;
                    SpecializationTextBox.Text = master.Specialization;
                }
                else
                {
                    MessageBox.Show("Мастер не найден", "Ошибка");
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

                var master = _context.Masters.FirstOrDefault(m => m.Id == _masterId);
                if (master != null)
                {
                    master.FirstName = FirstNameTextBox.Text.Trim();
                    master.LastName = LastNameTextBox.Text.Trim();
                    master.PhoneNumber = PhoneTextBox.Text.Trim();
                    master.Email = EmailTextBox.Text.Trim();
                    master.Specialization = SpecializationTextBox.Text.Trim();

                    await _context.SaveChangesAsync();

                    MessageBox.Show("Данные мастера обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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
