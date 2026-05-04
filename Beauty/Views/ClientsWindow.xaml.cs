using System.Windows;
using System.Windows.Data;
using Beauty.Data;
using Beauty.Models;
using Beauty.Services;

namespace Beauty.Views
{
    public partial class ClientsWindow : Window
    {
        private BeautyContext? _context;
        private ClientService? _clientService;
        private List<Client> _allClients = new();

        public ClientsWindow()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new BeautyContext();
                _clientService = new ClientService(_context);
                await LoadClients();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации: {ex.Message}", "Ошибка");
            }
        }

        private async Task LoadClients()
        {
            try
            {
                if (_clientService == null) return;

                _allClients = await _clientService.GetAllClientsAsync();
                ClientsDataGrid.ItemsSource = _allClients;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке клиентов: {ex.Message}", "Ошибка");
            }
        }

        private async void OnAddClientClick(object sender, RoutedEventArgs e)
        {
            var dialog = new AddClientDialog();
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                await LoadClients();
            }
        }

        private void OnSearchClick(object sender, RoutedEventArgs e)
        {
            var searchText = SearchTextBox.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                ClientsDataGrid.ItemsSource = _allClients;
            }
            else
            {
                var filtered = _allClients
                    .Where(c => c.LastName.ToLower().Contains(searchText) || 
                                c.FirstName.ToLower().Contains(searchText))
                    .ToList();
                ClientsDataGrid.ItemsSource = filtered;
            }
        }

        private void OnEditClick(object sender, RoutedEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem is Client client)
            {
                var dialog = new EditClientDialog(client.Id);
                dialog.Owner = this;
                if (dialog.ShowDialog() == true)
                {
                    _ = LoadClients();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите клиента для редактирования", "Предупреждение");
            }
        }

        private async void OnDeleteClick(object sender, RoutedEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem is Client client)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить клиента {client.FullName}?\nЭто действие нельзя отменить.", 
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_context != null)
                        {
                            _context.Clients.Remove(client);
                            await _context.SaveChangesAsync();
                            MessageBox.Show("Клиент успешно удален.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            _ = LoadClients();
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
                MessageBox.Show("Пожалуйста, выберите клиента для удаления", "Предупреждение");
            }
        }

        private void OnVisitHistoryClick(object sender, RoutedEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem is Client client)
            {
                var historyDialog = new ClientVisitHistoryDialog(client);
                historyDialog.Owner = this;
                historyDialog.ShowDialog();
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите клиента", "Предупреждение");
            }
        }
    }
}
