using Hangfire;
using Microsoft.AspNetCore.Mvc;
using ToDoDiligent.Services;

namespace ToDoDiligent.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly IBackgroundJobClient _backgroundJobClient;

        public JobsController(IBackgroundJobClient backgroundJobClient)
        {
            _backgroundJobClient = backgroundJobClient;
        }

        [HttpPost("delete-old-todos")]
        public IActionResult EnqueueDeleteOldTodos()
        {
            
            _backgroundJobClient.Enqueue<ITodoCleanupService>(service => service.DeleteOldTodosAsync());
            return Ok("Job enqueued!");
        }
    }
}
