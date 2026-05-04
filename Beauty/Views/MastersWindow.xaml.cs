using System.Windows;
using Beauty.Data;
using Beauty.Models;
using Beauty.Services;
using Microsoft.EntityFrameworkCore;

namespace Beauty.Views
{
    public partial class MastersWindow : Window
    {
        private BeautyContext? _context;
        private MasterService? _masterService;
        private List<Master> _allMasters = new();

        public MastersWindow()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new BeautyContext();
                _masterService = new MasterService(_context);
                await LoadMasters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации: {ex.Message}", "Ошибка");
            }
        }

        private async Task LoadMasters()
        {
            try
            {
                if (_masterService == null) return;

                _allMasters = await _masterService.GetAllMastersAsync();
                MastersDataGrid.ItemsSource = _allMasters;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке мастеров: {ex.Message}", "Ошибка");
            }
        }

        private void OnAddMasterClick(object sender, RoutedEventArgs e)
        {
            var dialog = new AddMasterDialog();
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                _ = LoadMasters();
            }
        }

        private void OnEditClick(object sender, RoutedEventArgs e)
        {
            if (MastersDataGrid.SelectedItem is Master master)
            {
                var dialog = new EditMasterDialog(master.Id);
                dialog.Owner = this;
                if (dialog.ShowDialog() == true)
                {
                    _ = LoadMasters();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите мастера для редактирования", "Предупреждение");
            }
        }

        private async void OnDeleteClick(object sender, RoutedEventArgs e)
        {
            if (MastersDataGrid.SelectedItem is Master master)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить мастера {master.FullName}?\nЭто действие нельзя отменить.", 
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_context != null)
                        {
                            _context.Masters.Remove(master);
                            await _context.SaveChangesAsync();
                            MessageBox.Show("Мастер успешно удален.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            _ = LoadMasters();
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
                MessageBox.Show("Пожалуйста, выберите мастера для удаления", "Предупреждение");
            }
        }

        private void OnProductivityClick(object sender, RoutedEventArgs e)
        {
            if (MastersDataGrid.SelectedItem is Master master)
            {
                if (_context != null)
                {
                    var completed = _context.Appointments
                        .Where(a => a.MasterId == master.Id && a.Status == AppointmentStatus.Completed)
                        .ToList();
                    
                    int count = completed.Count;
                    decimal revenue = completed.Sum(a => a.TotalPrice);

                    MessageBox.Show($"Производительность мастера: {master.FullName}\n\nКоличество завершенных визитов: {count}\nСуммарная выручка: {revenue} ₽", 
                        "Статистика", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите мастера", "Предупреждение");
            }
        }

        private void OnSearchClick(object sender, RoutedEventArgs e)
        {
            var searchText = SearchTextBox.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                MastersDataGrid.ItemsSource = _allMasters;
            }
            else
            {
                var filtered = _allMasters
                    .Where(m => m.FullName.ToLower().Contains(searchText) ||
                                m.Specialization.ToLower().Contains(searchText))
                    .ToList();
                MastersDataGrid.ItemsSource = filtered;
            }
        }

        private async void OnRefreshClick(object sender, RoutedEventArgs e)
        {
            await LoadMasters();
        }
    }
}
