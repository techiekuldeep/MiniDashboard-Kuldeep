using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniDashboard.App.Services;
using MiniDashboard.Application.DTOs;
using System.Collections.ObjectModel;
using System.Windows.Data;
using System.Linq;
using System.ComponentModel;
using System.Net.Http;

namespace MiniDashboard.App.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IApiClient _apiClient;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsLoading))]
        [NotifyCanExecuteChangedFor(nameof(SaveItemCommand))]
        private bool _isDataLoading;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        // Backing field for the item list
        public ObservableCollection<ItemViewModel> Items { get; } = new ObservableCollection<ItemViewModel>();

        // Property used for searching/filtering
        [ObservableProperty]
        private string _searchQuery = string.Empty;

        // Currently selected item in the list (for viewing/editing)
        [ObservableProperty]
        private ItemViewModel? _selectedItem;

        // Item being edited or added (a separate, disposable object)
        [ObservableProperty]
        private ItemViewModel _editItem = new ItemViewModel();

        // Helper property
        public bool IsLoading => IsDataLoading;

        // Keep a reference to previously subscribed EditItem to unsubscribe properly
        private ItemViewModel? _previousEditItem;

        // Public parameterless constructor for XAML designer (uses a lightweight design-time IApiClient)
        public MainViewModel() : this(new DesignTimeApiClient())
        {
        }

        // Primary constructor used at runtime (DI)
        public MainViewModel(IApiClient apiClient)
        {
            _apiClient = apiClient;
            // Initialize list view for sorting/filtering in WPF
            CollectionViewSource.GetDefaultView(Items).SortDescriptions.Add(
                new System.ComponentModel.SortDescription(nameof(ItemViewModel.Name), System.ComponentModel.ListSortDirection.Ascending));

            // Hook events for the initial EditItem instance
            if (EditItem != null)
            {
                _previousEditItem = EditItem;
                _previousEditItem.PropertyChanged += EditItem_PropertyChanged;
            }
        }

        // --- Commands and Logic ---

        [RelayCommand]
        public async Task LoadItemsAsync()
        {
            IsDataLoading = true;
            ErrorMessage = string.Empty;
            try
            {
                var dtos = await _apiClient.GetItemsAsync();

                // If the concrete client used a cache fallback, surface a friendly message
                if (_apiClient is MiniDashboard.App.Services.ItemApiClient concreteClient && concreteClient.LastCallUsedCache)
                {
                    ErrorMessage = "Offline - showing cached data.";
                }

                if (dtos == null)
                {
                    ErrorMessage = "No data returned from the API.";
                    Items.Clear();
                    return;
                }

                Items.Clear();
                foreach (var dto in dtos)
                {
                    Items.Add(new ItemViewModel(dto));
                }
            }
            catch (HttpRequestException ex)
            {
                // Good, actionable message for offline/API unreachable scenarios
                ErrorMessage = $"Unable to reach API. Check your network / API status. ({ex.Message})";
                Items.Clear();
            }
            catch (TaskCanceledException ex)
            {
                // Request timeout or canceled
                ErrorMessage = $"Request timed out or was canceled. ({ex.Message})";
                Items.Clear();
            }
            catch (Exception ex)
            {
                // Fallback for any other unexpected errors
                ErrorMessage = $"Error: {ex.Message}";
                Items.Clear();
            }
            finally
            {
                IsDataLoading = false;
            }
        }

        // Executes a search against the API and updates the list
        [RelayCommand]
        private async Task SearchItemsAsync()
        {
            IsDataLoading = true;
            ErrorMessage = string.Empty;
            try
            {
                var dtos = await _apiClient.SearchItemsAsync(SearchQuery);
                Items.Clear();
                foreach (var dto in dtos)
                {
                    Items.Add(new ItemViewModel(dto));
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error during search: {ex.Message}";
            }
            finally
            {
                IsDataLoading = false;
            }
        }

        [RelayCommand]
        private void StartEdit(ItemViewModel item)
        {
            // Clone the item for editing so changes aren't reflected until Save
            EditItem = new ItemViewModel(item.ToDto());
            SelectedItem = item;
        }

        [RelayCommand]
        private void StartAdd()
        {
            // Prepare an empty VM for adding
            EditItem = new ItemViewModel();
            SelectedItem = null;
        }

        [RelayCommand(CanExecute = nameof(CanSave))]
        private async Task SaveItemAsync()
        {
            IsDataLoading = true;
            try
            {
                ItemDto resultDto;
                if (EditItem.Id == 0)
                {
                    // Add New
                    resultDto = await _apiClient.AddItemAsync(EditItem.ToDto());
                }
                else
                {
                    // Update Existing
                    resultDto = await _apiClient.UpdateItemAsync(EditItem.ToDto());
                }

                // Refresh list to show changes (especially important for new ID generation)
                await LoadItemsAsync();

                // Clear the edit state
                EditItem = new ItemViewModel();
                SelectedItem = null;

            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error during save: {ex.Message}";
            }
            finally
            {
                IsDataLoading = false;
            }
        }

        private bool CanSave() => EditItem != null && EditItem.IsValid && !IsDataLoading;

        [RelayCommand]
        private async Task DeleteItemAsync(ItemViewModel item)
        {
            IsDataLoading = true;
            try
            {
                await _apiClient.DeleteItemAsync(item.Id);
                await LoadItemsAsync(); // Refresh list after deletion
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error during deletion: {ex.Message}";
            }
            finally
            {
                IsDataLoading = false;
            }
        }

        // Called by source-generated property setter when EditItem changes
        partial void OnEditItemChanged(ItemViewModel value)
        {
            // Unsubscribe old
            if (_previousEditItem != null)
            {
                _previousEditItem.PropertyChanged -= EditItem_PropertyChanged;
            }

            // Subscribe new
            _previousEditItem = value;
            if (_previousEditItem != null)
            {
                _previousEditItem.PropertyChanged += EditItem_PropertyChanged;
            }

            // Ensure command state updates when the edit target changes
            SaveItemCommand.NotifyCanExecuteChanged();
        }

        // Called by source-generated property setter when IsDataLoading changes (redundant with attribute but safe)
        partial void OnIsDataLoadingChanged(bool value)
        {
            SaveItemCommand.NotifyCanExecuteChanged();
        }

        private void EditItem_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // Only notify the command when properties that affect validation change
            if (e.PropertyName == nameof(ItemViewModel.Name) ||
                e.PropertyName == nameof(ItemViewModel.Price) ||
                e.PropertyName == nameof(ItemViewModel.IsValid))
            {
                SaveItemCommand.NotifyCanExecuteChanged();
            }
        }

        // Lightweight design-time IApiClient used by the parameterless ctor (not used at runtime)
        private class DesignTimeApiClient : IApiClient
        {
            private readonly List<ItemDto> _items = new List<ItemDto>
            {
                new ItemDto { Id = 1, Name = "Laptop Dock", Description = "USB-C Dock", Price = 149.99m },
                new ItemDto { Id = 2, Name = "Mechanical Keyboard", Description = "TKL keyboard", Price = 95.50m },
                new ItemDto { Id = 3, Name = "4K Monitor", Description = "27-inch 4K", Price = 450.00m }
            };

            public Task<ItemDto> AddItemAsync(ItemDto item)
            {
                var nextId = _items.Any() ? _items.Max(i => i.Id) + 1 : 1;
                var newItem = item with { Id = nextId };
                _items.Add(newItem);
                return Task.FromResult(newItem);
            }

            public Task DeleteItemAsync(int id)
            {
                var found = _items.FirstOrDefault(i => i.Id == id);
                if (found != null) _items.Remove(found);
                return Task.CompletedTask;
            }

            public Task<ItemDto?> GetItemByIdAsync(int id)
            {
                var item = _items.FirstOrDefault(i => i.Id == id);
                return Task.FromResult<ItemDto?>(item);
            }

            public Task<IReadOnlyList<ItemDto>> GetItemsAsync()
            {
                return Task.FromResult<IReadOnlyList<ItemDto>>(_items.ToList());
            }

            public Task<IReadOnlyList<ItemDto>> SearchItemsAsync(string query)
            {
                var q = (query ?? string.Empty).ToLowerInvariant();
                var results = _items.Where(i => i.Name.ToLowerInvariant().Contains(q) || i.Description.ToLowerInvariant().Contains(q)).ToList();
                return Task.FromResult<IReadOnlyList<ItemDto>>(results);
            }

            public Task<ItemDto> UpdateItemAsync(ItemDto item)
            {
                var found = _items.FirstOrDefault(i => i.Id == item.Id);
                if (found != null)
                {
                    _items.Remove(found);
                    _items.Add(item);
                }
                return Task.FromResult(item);
            }
        }
    }
}
