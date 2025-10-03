using Application.ToDoItem;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using ToDoDiligent.Hubs;
using Microsoft.EntityFrameworkCore;
using Persistance;

namespace ToDoDiligent.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TodoItemsController : BaseApiController
    {
        private readonly DataContext _context;
        private readonly IHubContext<TodoHub> _hubContext;

        public TodoItemsController(DataContext context, IHubContext<TodoHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }
        [AllowAnonymous]
        [HttpGet("testSignalR")]
        public async Task<IActionResult> TestSignalR([FromServices] IHubContext<TodoHub> hub)
        {
            await hub.Clients.All.SendAsync("ReceiveTodoUpdate", 999, "Test", "Test", DateTime.UtcNow, "User", false, null);
            return Ok("Sent!");
        }

        [HttpPost]
        public async Task<IActionResult> Create(Create.CreateTodoItemCommand command)
        {
            var result = await Mediator.Send(command);

            if (!result.IsSuccess)
                return BadRequest(result.Error);

            var todoItem = await _context.TodoItems.FindAsync(result.Value);
            await _hubContext.Clients.All.SendAsync(
                "ReceiveTodoUpdate",
                todoItem.Id,
                todoItem.Title,
                todoItem.Description,
                todoItem.CreatedAt,
                todoItem.AppUserId,
                todoItem.IsCompleted,
                todoItem.CompletedAt
            );

            return Ok(result.Value);

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return HandleResult(await Mediator.Send(new Details.Query { Id = id }));
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = User?.FindFirst("uid")?.Value;
            if (userId == null) return Unauthorized();

            var todos = await Mediator.Send(new List.Query { AppUserId = userId });
            return HandleResult(todos);
        }
        [HttpPost("bulk-complete")]
        public async Task<IActionResult> BulkComplete([FromBody] List<int> ids)
        {
            return HandleResult(await Mediator.Send(new BulkComplete.Command { Ids = ids }));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Update.UpdateTodoItemCommand command)
        {
            command.Id = id;
            return HandleResult(await Mediator.Send(command));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return HandleResult(await Mediator.Send(new Delete.Command { Id = id }));
        }
    }
}
