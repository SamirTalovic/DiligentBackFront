using Hangfire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDiligent.Services;

namespace WorkerService.Service
{
    public class RecurringJobStarter : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;

        public RecurringJobStarter(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            // Schedule recurring job every 1 minute
            RecurringJob.AddOrUpdate<ITodoCleanupService>(
                "delete-old-todos",
                service => service.DeleteOldTodosAsync(),
                Cron.Minutely);

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
