using System.Windows;
using Beauty.Data;
using Microsoft.EntityFrameworkCore;

namespace Beauty.Views
{
    public partial class TransactionHistoryWindow : Window
    {
        private BeautyContext? _context;

        public TransactionHistoryWindow()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new BeautyContext();
                await LoadTransactionHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации: {ex.Message}", "Ошибка");
            }
        }

        private async Task LoadTransactionHistory()
        {
            try
            {
                if (_context == null) return;

                // Load all inventory items and their history
                var inventories = await _context.Inventories
                    .OrderByDescending(i => i.Id)
                    .ToListAsync();

                var transactionData = inventories.Select(i => new TransactionItem
                {
                    Date = DateTime.Now,
                    ProductName = i.ProductName,
                    Category = i.Category,
                    Quantity = i.QuantityOnHand,
                    MinimumQuantity = i.MinimumQuantity,
                    LastRestockDate = i.LastRestockDate != DateTime.MinValue ? i.LastRestockDate.ToString("dd.MM.yyyy") : "Не пополнялось",
                    Status = i.QuantityOnHand < i.MinimumQuantity ? "⚠️ Низкий уровень" : "✅ В норме"
                }).ToList();

                TransactionDataGrid.ItemsSource = transactionData;

                // Calculate totals
                int totalItems = inventories.Count;
                int lowStockItems = inventories.Count(i => i.QuantityOnHand < i.MinimumQuantity);
                decimal totalValue = inventories.Sum(i => i.QuantityOnHand * i.PricePerUnit);

                TotalIncomeTextBlock.Text = totalItems.ToString();
                TotalOutcomeTextBlock.Text = lowStockItems.ToString();
                NetInventoryTextBlock.Text = totalValue.ToString("N2") + " ₽";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке истории: {ex.Message}", "Ошибка");
            }
        }

        private void OnFilterByTypeClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Фильтрация по статусу:\n\n" +
                "✅ В норме - достаточно товара\n" +
                "⚠️ Низкий уровень - нужно пополнить\n" +
                "❌ Отсутствует - нулевой остаток",
                "Фильтры");
        }

        private async void OnRefreshClick(object sender, RoutedEventArgs e)
        {
            await LoadTransactionHistory();
        }

        private class TransactionItem
        {
            public DateTime Date { get; set; }
            public string? ProductName { get; set; }
            public string? Category { get; set; }
            public int Quantity { get; set; }
            public int MinimumQuantity { get; set; }
            public string? LastRestockDate { get; set; }
            public string? Status { get; set; }
        }
    }
}

