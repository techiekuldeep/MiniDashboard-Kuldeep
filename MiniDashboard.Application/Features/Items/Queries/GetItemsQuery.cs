using MediatR;
using MiniDashboard.Application.DTOs;
using MiniDashboard.Domain.Interfaces;

namespace MiniDashboard.Application.Features.Items.Queries
{
    // The Query: Requests a list of Item DTOs
    public record GetItemsQuery : IRequest<IReadOnlyList<ItemDto>>;

    // The Query Handler
    public class GetItemsQueryHandler : IRequestHandler<GetItemsQuery, IReadOnlyList<ItemDto>>
    {
        private readonly IItemRepository _itemRepository;
        // Inject ILogger<T> here

        public GetItemsQueryHandler(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        public async Task<IReadOnlyList<ItemDto>> Handle(GetItemsQuery request, CancellationToken cancellationToken)
        {
            var items = await _itemRepository.GetAllAsync();

            // Map the Domain Entities to DTOs before returning
            return items.Select(item => new ItemDto // This needs to be written
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Price = item.Price
            }).ToList();
        }
    }
}
