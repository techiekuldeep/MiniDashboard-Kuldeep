using MediatR;
using MiniDashboard.Application.DTOs;
using MiniDashboard.Domain.Interfaces;

namespace MiniDashboard.Application.Features.Items.Queries
{
    // Query: Requests a list of Item DTOs based on a search string
    public record SearchItemsQuery : IRequest<IReadOnlyList<ItemDto>>
    {
        public string Query { get; init; } = string.Empty;
    }

    // Handler for the SearchItemsQuery
    public class SearchItemsQueryHandler : IRequestHandler<SearchItemsQuery, IReadOnlyList<ItemDto>>
    {
        private readonly IItemRepository _itemRepository;

        public SearchItemsQueryHandler(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        public async Task<IReadOnlyList<ItemDto>> Handle(SearchItemsQuery request, CancellationToken cancellationToken)
        {
            // Use the specific SearchAsync method defined in IItemRepository 
            var items = await _itemRepository.SearchAsync(request.Query);

            // Map the Domain Entities to DTOs before returning
            return items.Select(item => new ItemDto
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Price = item.Price
            }).ToList();
        }
    }
}
