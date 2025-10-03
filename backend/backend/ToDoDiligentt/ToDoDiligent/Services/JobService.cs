using Microsoft.EntityFrameworkCore;
using Persistance;

namespace ToDoDiligent.Services
{
    public interface ITodoCleanupService
    {
        Task DeleteOldTodosAsync();
    }

    public class TodoCleanupService : ITodoCleanupService
    {
        private readonly DataContext _context;

        public TodoCleanupService(DataContext context)
        {
            _context = context;
        }

        public async Task DeleteOldTodosAsync()
        {
            var cutoff = DateTime.UtcNow.AddMinutes(-2);
            var oldTodos = await _context.TodoItems
                .Where(t => t.CreatedAt < cutoff)
                .ToListAsync();

            if (oldTodos.Any())
            {
                _context.TodoItems.RemoveRange(oldTodos);
                await _context.SaveChangesAsync();
            }
        }
    }
}
