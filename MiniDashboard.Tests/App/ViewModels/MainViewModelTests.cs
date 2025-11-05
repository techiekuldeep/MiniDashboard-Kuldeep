using MiniDashboard.App.Services;
using MiniDashboard.App.ViewModels;
using MiniDashboard.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MiniDashboard.Tests.App.ViewModels
{
    public class MainViewModelTests
    {
        [Fact]
        public async Task LoadItems_PopulatesItems_WhenApiReturnsData()
        {
            // Arrange
            var api = new FakeApiClient_ReturnsData();
            var vm = new MainViewModel(api);

            // Act
            await vm.LoadItemsAsync();

            // Assert
            Assert.Equal(3, vm.Items.Count);
            Assert.Equal(string.Empty, vm.ErrorMessage);
            Assert.False(vm.IsLoading);
        }

        [Fact]
        public async Task LoadItems_SetsErrorMessage_WhenApiThrowsHttpRequestException()
        {
            // Arrange
            var api = new FakeApiClient_ThrowsOffline();
            var vm = new MainViewModel(api);

            // Act
            await vm.LoadItemsAsync();

            // Assert
            Assert.Contains("Unable to reach API", vm.ErrorMessage);
            Assert.Empty(vm.Items);
            Assert.False(vm.IsLoading);
        }

        [Fact]
        public void SaveCommand_CanExecute_ReflectsValidationAndLoading()
        {
            // Arrange
            var api = new FakeApiClient_ReturnsData(); // not used for this test
            var vm = new MainViewModel(api);

            // EditItem initially invalid (empty name)
            vm.EditItem = new ItemViewModel();
            vm.EditItem.Name = "";
            vm.EditItem.Price = -1m;
            ICommand saveCmd = vm.SaveItemCommand;

            // Invalid -> cannot execute
            Assert.False(saveCmd.CanExecute(null));

            // Make valid
            vm.EditItem.Name = "Valid";
            vm.EditItem.Price = 1.23m;
            // Command state should be updated by property notifications, but call Notify manually if needed:
            vm.SaveItemCommand.NotifyCanExecuteChanged();

            Assert.True(saveCmd.CanExecute(null));

            // While loading, command should not be executable
            vm.IsDataLoading = true;
            vm.SaveItemCommand.NotifyCanExecuteChanged();
            Assert.False(saveCmd.CanExecute(null));

            // Reset loading
            vm.IsDataLoading = false;
            vm.SaveItemCommand.NotifyCanExecuteChanged();
            Assert.True(saveCmd.CanExecute(null));
        }

        // Fake API client that returns a static list
        private class FakeApiClient_ReturnsData : IApiClient
        {
            public Task<ItemDto> AddItemAsync(ItemDto item) => Task.FromResult(item with { Id = 1 });
            public Task DeleteItemAsync(int id) => Task.CompletedTask;
            public Task<ItemDto?> GetItemByIdAsync(int id) => Task.FromResult<ItemDto?>(null);
            public Task<IReadOnlyList<ItemDto>> GetItemsAsync() =>
                Task.FromResult<IReadOnlyList<ItemDto>>(new List<ItemDto>
                {
                    new ItemDto { Id = 1, Name = "A", Description = "a", Price = 1m },
                    new ItemDto { Id = 2, Name = "B", Description = "b", Price = 2m },
                    new ItemDto { Id = 3, Name = "C", Description = "c", Price = 3m }
                });
            public Task<IReadOnlyList<ItemDto>> SearchItemsAsync(string query) => GetItemsAsync();
            public Task<ItemDto> UpdateItemAsync(ItemDto item) => Task.FromResult(item);
        }

        // Fake API client that simulates offline by throwing HttpRequestException
        private class FakeApiClient_ThrowsOffline : IApiClient
        {
            public Task<ItemDto> AddItemAsync(ItemDto item) => Task.FromResult(item);
            public Task DeleteItemAsync(int id) => Task.CompletedTask;
            public Task<ItemDto?> GetItemByIdAsync(int id) => throw new HttpRequestException("No connectivity");
            public Task<IReadOnlyList<ItemDto>> GetItemsAsync() => throw new HttpRequestException("No connectivity");
            public Task<IReadOnlyList<ItemDto>> SearchItemsAsync(string query) => throw new HttpRequestException("No connectivity");
            public Task<ItemDto> UpdateItemAsync(ItemDto item) => throw new HttpRequestException("No connectivity");
        }
    }
}
