using MediatR;
using MiniDashboard.Application.DTOs;
using MiniDashboard.Domain.Interfaces;

namespace MiniDashboard.Application.Features.Items.Commands
{
    // Command: Contains data required to update an existing Item
    public record UpdateItemCommand : IRequest<ItemDto>
    {
        // ID is required for update
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public decimal Price { get; init; }
    }

    // Handler for the UpdateItemCommand
    public class UpdateItemCommandHandler : IRequestHandler<UpdateItemCommand, ItemDto>
    {
        private readonly IItemRepository _itemRepository;

        public UpdateItemCommandHandler(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        public async Task<ItemDto> Handle(UpdateItemCommand request, CancellationToken cancellationToken)
        {
            // 1. Retrieve the existing entity
            var itemToUpdate = await _itemRepository.GetByIdAsync(request.Id);

            if (itemToUpdate == null)
            {
                // In a real app, throw a custom exception (e.g., NotFoundException)
                throw new ApplicationException($"Item with ID {request.Id} not found for update.");
            }

            // 2. Domain Logic: Use the entity's behavior method to update its state
            itemToUpdate.UpdateDetails(request.Name, request.Description, request.Price);

            // 3. Persistence: Save the changes
            await _itemRepository.UpdateAsync(itemToUpdate);

            // 4. Return: Map the updated Domain Entity back to a DTO
            return new ItemDto
            {
                Id = itemToUpdate.Id,
                Name = itemToUpdate.Name,
                Description = itemToUpdate.Description,
                Price = itemToUpdate.Price
            };
        }
    }
}
