using MediatR;
using Microsoft.AspNetCore.Mvc;
using MiniDashboard.Application.Features.Items.Commands;
using MiniDashboard.Application.Features.Items.Queries;

namespace MiniDashboard.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ItemsController> _logger;

        // Inject IMediator and ILogger
        public ItemsController(IMediator mediator, ILogger<ItemsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        // GET /api/items 
        [HttpGet]
        public async Task<IActionResult> GetItems()
        {
            _logger.LogInformation("Handling GetItems request");
            var items = await _mediator.Send(new GetItemsQuery());
            return Ok(items); // Returns 200 OK
        }

        // GET /api/items/{id}
        [HttpGet("{id}")]
        
        [ProducesResponseType(StatusCodes.Status200OK)]
        
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        
        public async Task<IActionResult> GetItem(int id)
        {
            var result = await _mediator.Send(new GetItemQuery { Id = id });
            return result != null?Ok(result) : NotFound();
    }

        // GET /api/items/search?query=xyz
        [HttpGet("search")]
        public async Task<IActionResult> SearchItems([FromQuery] string query)
        {
            var items = await _mediator.Send(new SearchItemsQuery { Query = query });
            return Ok(items);
        }

        // POST /api/items
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddItem([FromBody] AddItemCommand command)
        {
            var item = await _mediator.Send(command);
            // Returns 201 Created with a Location header pointing to the new resource
            return CreatedAtAction(nameof(GetItem), new { id = item.Id }, item);
    }

        // PUT /api/items/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateItem(int id, [FromBody] UpdateItemCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest(new { Error = "ID mismatch." });
            }
            try
            {
                var updatedItem = await _mediator.Send(command);
                return Ok(updatedItem);
            }
            catch (ApplicationException ex) when (ex.Message.Contains("not found"))
            {
                return NotFound(new { Error = ex.Message });
            }
        }

        // DELETE /api/items/{id} 
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteItem(int id)
        {
            try
            {
                await _mediator.Send(new DeleteItemCommand { Id = id });
                return NoContent(); // Returns 204 No Content for successful deletion
            }
            catch (ApplicationException ex) when (ex.Message.Contains("not found"))
            {
                return NotFound(new { Error = ex.Message });
            }
        }
    }
}
