using Application.Core;
using Domains;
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
    public class List
    {
        public class Query : IRequest<Result<List<TodoItem>>>
        {
            public string AppUserId { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<List<TodoItem>>>
        {
            private readonly DataContext _context;
            public Handler(DataContext context) { _context = context; }

            public async Task<Result<List<TodoItem>>> Handle(Query request, CancellationToken cancellationToken)
            {
                var todos = await _context.TodoItems
                                          .Where(t => t.AppUserId == request.AppUserId)
                                          .ToListAsync();

                return Result<List<TodoItem>>.Success(todos);
            }
        }
    }
}