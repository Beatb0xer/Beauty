using System.Windows;
using Beauty.Data;
using Beauty.Models;
using Beauty.Services;
using Microsoft.EntityFrameworkCore;

namespace Beauty.Views
{
    public partial class InventoryWindow : Window
    {
        private BeautyContext? _context;
        private InventoryService? _inventoryService;
        private List<Inventory> _allItems = new();

        public InventoryWindow()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new BeautyContext();
                _inventoryService = new InventoryService(_context);
                await LoadInventory();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации: {ex.Message}", "Ошибка");
            }
        }

        private async Task LoadInventory()
        {
            try
            {
                if (_context == null) return;

                _allItems = await _context.Inventories.ToListAsync();
                InventoryDataGrid.ItemsSource = _allItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке товаров: {ex.Message}", "Ошибка");
            }
        }

        private void OnAddInventoryClick(object sender, RoutedEventArgs e)
        {
            var dialog = new AddInventoryDialog();
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                _ = LoadInventory();
            }
        }

        private void OnEditClick(object sender, RoutedEventArgs e)
        {
            if (InventoryDataGrid.SelectedItem is Inventory item)
            {
                var dialog = new EditInventoryDialog(item.Id);
                dialog.Owner = this;
                if (dialog.ShowDialog() == true)
                {
                    _ = LoadInventory();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите товар для редактирования", "Предупреждение");
            }
        }

        private async void OnDeleteClick(object sender, RoutedEventArgs e)
        {
            if (InventoryDataGrid.SelectedItem is Inventory item)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить товар '{item.ProductName}'?\nЭто действие нельзя отменить.", 
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_context != null)
                        {
                            _context.Inventories.Remove(item);
                            await _context.SaveChangesAsync();
                            MessageBox.Show("Товар успешно удален.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            _ = LoadInventory();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите товар для удаления", "Предупреждение");
            }
        }

        private void OnLowStockClick(object sender, RoutedEventArgs e)
        {
            var lowStockItems = _allItems
                .Where(i => i.QuantityOnHand <= i.MinimumQuantity)
                .ToList();

            if (lowStockItems.Any())
            {
                var message = "Товары с низким уровнем запаса:\n\n";
                foreach (var item in lowStockItems)
                {
                    message += $"• {item.ProductName}: {item.QuantityOnHand}/{item.MinimumQuantity}\n";
                }
                MessageBox.Show(message, "Низкие остатки", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                MessageBox.Show("Все товары имеют достаточный уровень запаса", "Информация");
            }
        }

        private void OnSearchClick(object sender, RoutedEventArgs e)
        {
            var searchText = SearchTextBox.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                InventoryDataGrid.ItemsSource = _allItems;
            }
            else
            {
                var filtered = _allItems
                    .Where(i => i.ProductName.ToLower().Contains(searchText) ||
                                i.Category.ToLower().Contains(searchText))
                    .ToList();
                InventoryDataGrid.ItemsSource = filtered;
            }
        }

        private async void OnRefreshClick(object sender, RoutedEventArgs e)
        {
            await LoadInventory();
        }
    }
}
