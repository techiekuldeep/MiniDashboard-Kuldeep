using MediatR;
using MiniDashboard.Domain.Interfaces;

namespace MiniDashboard.Application.Features.Items.Commands
{
    // Command: Only requires the ID of the item to delete
    public record DeleteItemCommand : IRequest<Unit> // Unit from MediatR is used for void/fire-and-forget
    {
        public int Id { get; init; }
    }

    // Handler for the DeleteItemCommand
    public class DeleteItemCommandHandler : IRequestHandler<DeleteItemCommand, Unit>
    {
        private readonly IItemRepository _itemRepository;

        public DeleteItemCommandHandler(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        public async Task<Unit> Handle(DeleteItemCommand request, CancellationToken cancellationToken)
        {
            // 1. Retrieve the entity
            var itemToDelete = await _itemRepository.GetByIdAsync(request.Id);

            if (itemToDelete == null)
            {
                // In a real app, throw a custom exception
                throw new ApplicationException($"Item with ID {request.Id} not found for deletion.");
            }

            // 2. Persistence: Delete the entity
            await _itemRepository.DeleteAsync(itemToDelete);

            // 3. Return: Unit.Value signals success
            return Unit.Value;
        }
    }
}
