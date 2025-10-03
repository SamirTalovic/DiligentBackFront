using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Persistance;
using ToDoDiligent.Services;
using WorkerService.Service;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    })
    .ConfigureServices((context, services) =>
    {
        IConfiguration configuration = context.Configuration;

        // DbContext - SQL Server
        services.AddDbContext<DataContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Hangfire - SQL Server
        services.AddHangfire(config =>
            config.UseSqlServerStorage(configuration.GetConnectionString("HangfireConnection")));
        services.AddHangfireServer();

        // Custom service
        services.AddScoped<ITodoCleanupService, TodoCleanupService>();
    })
    .Build();

/// Register recurring job safely after host built
using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DataContext>();
    db.Database.Migrate(); // applies migrations, creates db if missing

    var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
    var cleanupService = scope.ServiceProvider.GetRequiredService<ITodoCleanupService>();

    // Schedule recurring job
    recurringJobManager.AddOrUpdate(
        "delete-old-todos",
        () => cleanupService.DeleteOldTodosAsync(),
        "*/1 * * * *" // every 1 minute
    );
}

await host.RunAsync();
