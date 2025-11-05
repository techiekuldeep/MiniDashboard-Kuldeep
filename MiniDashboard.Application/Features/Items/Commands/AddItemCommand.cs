using MediatR;
using MiniDashboard.Application.DTOs;
using MiniDashboard.Domain.Entities;
using MiniDashboard.Domain.Interfaces;

namespace MiniDashboard.Application.Features.Items.Commands
{
    // The Command: Contains data required to create a new Item
    public record AddItemCommand : IRequest<ItemDto>
    {
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public decimal Price { get; init; }
    }

    // The Command Handler
    public class AddItemCommandHandler : IRequestHandler<AddItemCommand, ItemDto>
    {
        private readonly IItemRepository _itemRepository;

        public AddItemCommandHandler(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        public async Task<ItemDto> Handle(AddItemCommand request, CancellationToken cancellationToken)
        {
            // 1. Domain Logic: Create the Domain Entity
            var item = new Item(request.Name, request.Description, request.Price);

            // 2. Persistence: Use the repository to persist the change
            var newItem = await _itemRepository.AddAsync(item);

            // 3. Return: Map the Domain Entity back to a DTO and return
            return new ItemDto
            {
                Id = newItem.Id,
                Name = newItem.Name,
                Description = newItem.Description,
                Price = newItem.Price
            };
        }
    }
}
