using MediatR;
using MiniDashboard.Application.DTOs;
using MiniDashboard.Domain.Interfaces;

namespace MiniDashboard.Application.Features.Items.Queries
{
    // Query: Requests a single ItemDto by ID
    public record GetItemQuery : IRequest<ItemDto?> // ItemDto? allows returning null for NotFound
    {
        public int Id { get; init; }
    }

    // Handler for the GetItemQuery
    public class GetItemQueryHandler : IRequestHandler<GetItemQuery, ItemDto?>
    {
        private readonly IItemRepository _itemRepository;

        public GetItemQueryHandler(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        public async Task<ItemDto?> Handle(GetItemQuery request, CancellationToken cancellationToken)
        {
            var item = await _itemRepository.GetByIdAsync(request.Id);

            if (item == null)
            {
                return null; // Signals a 404 Not Found to the API Controller
            }

            // Map Domain Entity to DTO
            return new ItemDto
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Price = item.Price
            };
        }
    }
}
