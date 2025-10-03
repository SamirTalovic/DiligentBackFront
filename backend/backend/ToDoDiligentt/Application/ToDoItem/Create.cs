using Application.Core;
using Domains;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using Persistance;
using ToDoDiligent.Hubs;

namespace Application.ToDoItem
{
    public class Create
    {
        public class CreateTodoItemCommand : IRequest<Result<int>>
        {
            public string Title { get; set; }
            public string Description { get; set; }
            public string AppUserId { get; set; }
        }

        public class Handler : IRequestHandler<CreateTodoItemCommand, Result<int>>
        {
            private readonly DataContext _context;
            private readonly IHubContext<TodoHub> _hubContext;

            public Handler(DataContext context, IHubContext<TodoHub> hubContext)
            {
                _context = context;
                _hubContext = hubContext;
            }

            public async Task<Result<int>> Handle(CreateTodoItemCommand request, CancellationToken cancellationToken)
            {
                var todoItem = new Domains.TodoItem
                {
                    Title = request.Title,
                    Description = request.Description,
                    CreatedAt = DateTime.UtcNow,
                    AppUserId = request.AppUserId
                };

                _context.TodoItems.Add(todoItem);

                var result = await _context.SaveChangesAsync(cancellationToken) > 0;
                if (!result)
                    return Result<int>.Failure("Failed to create todo item");
                Console.WriteLine("rADI");

                return Result<int>.Success(todoItem.Id);
            }
        }

        public class Validator : AbstractValidator<CreateTodoItemCommand>
        {
            public Validator()
            {
                RuleFor(x => x.Title).NotEmpty();
                RuleFor(x => x.Description).NotEmpty();
                RuleFor(x => x.AppUserId).NotEmpty();
            }
        }
    }
}
