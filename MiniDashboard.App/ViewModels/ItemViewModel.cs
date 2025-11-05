using CommunityToolkit.Mvvm.ComponentModel;
using MiniDashboard.Application.DTOs;

namespace MiniDashboard.App.ViewModels
{
    // Wraps the DTO for UI presentation and editing
    public partial class ItemViewModel : ObservableObject
    {
        [ObservableProperty]
        private int _id;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsValid))] // Notify validation change on property change
        private string _name = string.Empty;

        [ObservableProperty]
        private string _description = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsValid))]
        private decimal _price;

        // Simple validation flag for the UI
        public bool IsValid => !string.IsNullOrWhiteSpace(Name) && Price >= 0;

        public ItemViewModel(ItemDto dto)
        {
            Id = dto.Id;
            Name = dto.Name;
            Description = dto.Description;
            Price = dto.Price;
        }

        // Constructor for creating a new item
        public ItemViewModel() { }

        // Method to convert back to DTO for API calls
        public ItemDto ToDto() => new ItemDto { Id = Id, Name = Name, Description = Description, Price = Price };
    }
}
