using System.Windows;
using Beauty.Data;
using Beauty.Models;
using Microsoft.EntityFrameworkCore;

namespace Beauty.Views
{
    public partial class ServicesWindow : Window
    {
        private BeautyContext? _context;
        private List<Service> _allServices = new();

        public ServicesWindow()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new BeautyContext();
                await LoadServices();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации: {ex.Message}", "Ошибка");
            }
        }

        private async Task LoadServices()
        {
            try
            {
                if (_context == null) return;

                _allServices = await _context.Services.ToListAsync();
                ServicesDataGrid.ItemsSource = _allServices;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке услуг: {ex.Message}", "Ошибка");
            }
        }

        private void OnAddServiceClick(object sender, RoutedEventArgs e)
        {
            var dialog = new AddServiceDialog();
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                _ = LoadServices();
            }
        }

        private void OnEditClick(object sender, RoutedEventArgs e)
        {
            if (ServicesDataGrid.SelectedItem is Service service)
            {
                var dialog = new EditServiceDialog(service.Id);
                dialog.Owner = this;
                if (dialog.ShowDialog() == true)
                {
                    _ = LoadServices();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите услугу для редактирования", "Предупреждение");
            }
        }

        private void OnEditPriceClick(object sender, RoutedEventArgs e)
        {
            if (ServicesDataGrid.SelectedItem is Service service)
            {
                var dialog = new EditServiceDialog(service.Id);
                dialog.Owner = this;
                if (dialog.ShowDialog() == true)
                {
                    _ = LoadServices();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите услугу", "Предупреждение");
            }
        }

        private async void OnDeleteClick(object sender, RoutedEventArgs e)
        {
            if (ServicesDataGrid.SelectedItem is Service service)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить услугу '{service.Name}'?\nЭто действие нельзя отменить.", 
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_context != null)
                        {
                            _context.Services.Remove(service);
                            await _context.SaveChangesAsync();
                            MessageBox.Show("Услуга успешно удалена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            _ = LoadServices();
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
                MessageBox.Show("Пожалуйста, выберите услугу для удаления", "Предупреждение");
            }
        }

        private async void OnRefreshClick(object sender, RoutedEventArgs e)
        {
            await LoadServices();
        }
    }
}
