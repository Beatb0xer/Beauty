using System.Windows;
using Beauty.Data;
using Beauty.Models;
using System.Linq;

namespace Beauty.Views
{
    public partial class EditInventoryDialog : Window
    {
        private BeautyContext? _context;
        private readonly int _inventoryId;

        public EditInventoryDialog(int inventoryId)
        {
            InitializeComponent();
            _inventoryId = inventoryId;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new BeautyContext();
                var item = _context.Inventories.FirstOrDefault(i => i.Id == _inventoryId);
                if (item != null)
                {
                    ProductNameTextBox.Text = item.ProductName;
                    CategoryTextBox.Text = item.Category;
                    QuantityTextBox.Text = item.QuantityOnHand.ToString();
                    MinQuantityTextBox.Text = item.MinimumQuantity.ToString();
                    PriceTextBox.Text = item.PricePerUnit.ToString();
                    SupplierTextBox.Text = item.Supplier;
                }
                else
                {
                    MessageBox.Show("Товар не найден", "Ошибка");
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

                var item = _context.Inventories.FirstOrDefault(i => i.Id == _inventoryId);
                if (item != null)
                {
                    item.ProductName = ProductNameTextBox.Text.Trim();
                    item.Category = CategoryTextBox.Text.Trim();
                    item.QuantityOnHand = quantity;
                    item.MinimumQuantity = minQuantity;
                    item.PricePerUnit = price;
                    item.Supplier = SupplierTextBox.Text.Trim();

                    await _context.SaveChangesAsync();

                    MessageBox.Show("Данные товара обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
