using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Xunit;
using MiniDashboard.Application.Features.Items.Commands;
using MiniDashboard.Domain.Entities;
using MiniDashboard.Domain.Interfaces;

namespace MiniDashboard.Tests.Application.Items.CommandHandlers
{
	public class AddItemCommandHandlerTests
	{
		[Fact]
		public async Task Handle_AddsItemAndReturnsDto()
		{
			// Arrange
			var fakeRepo = new FakeItemRepository();
			var handler = new AddItemCommandHandler(fakeRepo);
			var command = new AddItemCommand
			{
				Name = "Test Item",
				Description = "Test Description",
				Price = 12.34m
			};

			// Act
			var result = await handler.Handle(command, CancellationToken.None);

			// Assert - repo was used
			Assert.True(fakeRepo.AddCalled);
			Assert.NotNull(fakeRepo.AddedItem);
			Assert.Equal(command.Name, fakeRepo.AddedItem!.Name);
			Assert.Equal(command.Description, fakeRepo.AddedItem.Description);
			Assert.Equal(command.Price, fakeRepo.AddedItem.Price);

			// Assert - returned DTO reflects repository result (Id assigned)
			Assert.Equal(fakeRepo.ReturnId, result.Id);
			Assert.Equal(command.Name, result.Name);
			Assert.Equal(command.Description, result.Description);
			Assert.Equal(command.Price, result.Price);
		}

		// Simple fake repository capturing the AddAsync call
		private class FakeItemRepository : IItemRepository
		{
			public bool AddCalled { get; private set; }
			public Item? AddedItem { get; private set; }
			public int ReturnId { get; } = 42;

			public Task<Item> AddAsync(Item item)
			{
				AddCalled = true;
				// create new Item via constructor
				var saved = new Item(item.Name, item.Description, item.Price);

				// Id has a private setter in the domain entity.
				// Use reflection in the test to simulate DB-assigned Id.
				var idProp = typeof(Item).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (idProp == null)
					throw new InvalidOperationException("Item.Id property not found via reflection.");
				idProp.SetValue(saved, ReturnId);

				AddedItem = saved;
				return Task.FromResult(saved);
			}

			// Unused members of the interface - minimal implementations
			public Task DeleteAsync(Item item) => Task.CompletedTask;
			public Task<Item?> GetByIdAsync(int id) => Task.FromResult<Item?>(null);
			public Task<IReadOnlyList<Item>> GetAllAsync() => Task.FromResult<IReadOnlyList<Item>>(new List<Item>());
			public Task<IReadOnlyList<Item>> SearchAsync(string query) => Task.FromResult<IReadOnlyList<Item>>(new List<Item>());
			public Task UpdateAsync(Item item) => Task.CompletedTask;
		}
	}
}
