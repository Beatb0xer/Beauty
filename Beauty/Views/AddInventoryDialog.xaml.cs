using System.Windows;
using Beauty.Data;
using Beauty.Models;

namespace Beauty.Views
{
    public partial class AddInventoryDialog : Window
    {
        private BeautyContext? _context;

        public AddInventoryDialog()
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

                if (string.IsNullOrWhiteSpace(ProductNameTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите название товара", "Предупреждение");
                    return;
                }

                if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity < 0)
                {
                    MessageBox.Show("Пожалуйста, введите корректное количество (целое число >= 0)", "Предупреждение");
                    return;
                }

                if (!int.TryParse(MinQuantityTextBox.Text, out int minQuantity) || minQuantity < 0)
                {
                    MessageBox.Show("Пожалуйста, введите корректный минимум (целое число >= 0)", "Предупреждение");
                    return;
                }

                if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price < 0)
                {
                    MessageBox.Show("Пожалуйста, введите корректную цену (число >= 0)", "Предупреждение");
                    return;
                }

                var item = new Inventory
                {
                    ProductName = ProductNameTextBox.Text.Trim(),
                    Category = CategoryTextBox.Text.Trim(),
                    QuantityOnHand = quantity,
                    MinimumQuantity = minQuantity,
                    PricePerUnit = price,
                    Supplier = SupplierTextBox.Text.Trim(),
                    LastRestockDate = DateTime.Now
                };

                _context.Inventories.Add(item);
                await _context.SaveChangesAsync();

                MessageBox.Show("Товар успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
