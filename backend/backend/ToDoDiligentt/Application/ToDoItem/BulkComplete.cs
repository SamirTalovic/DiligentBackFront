using Application.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ToDoItem
{
    public class BulkComplete
    {
        public class Command : IRequest<Result<Unit>>
        {
            public List<int> Ids { get; set; } = new();
        }

        public class Handler : IRequestHandler<Command, Result<Unit>>
        {
            private readonly DataContext _context;

            public Handler(DataContext context)
            {
                _context = context;
            }

            public async Task<Result<Unit>> Handle(Command request, CancellationToken cancellationToken)
            {
                var todos = await _context.TodoItems
                    .Where(x => request.Ids.Contains(x.Id) && !x.IsCompleted)
                    .ToListAsync(cancellationToken);

                if (!todos.Any())
                    return Result<Unit>.Failure("No matching uncompleted todos found");

                foreach (var todo in todos)
                {
                    todo.IsCompleted = true;
                    todo.CompletedAt = DateTime.UtcNow;
                }

                var success = await _context.SaveChangesAsync(cancellationToken) > 0;

                return success
                    ? Result<Unit>.Success(Unit.Value)
                    : Result<Unit>.Failure("Failed to mark todos as completed");
            }
        }
    }
}
