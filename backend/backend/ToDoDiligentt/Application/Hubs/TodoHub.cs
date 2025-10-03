using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ToDoDiligent.Hubs
{
    [Authorize]
    public class TodoHub : Hub
    {
    }
}
