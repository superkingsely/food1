using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using Service.Contracts;
using Hangfire;

public class StockJobs : IHostedService
{
    private readonly ILogger<StockJobs> _logger;
    private readonly IServiceProvider _serviceProvider;

    public StockJobs(ILogger<StockJobs> logger, IConfiguration configuration, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        RecurringJob.AddOrUpdate<IItemStoreLocationService>(
            "full-stock-count",
            service => service.AdminLowStockNotif("016421a6-d17a-44ce-8b53-93d8433b86f3"),
            "0 2 * * *", //run everyday at 2am
            TimeZoneInfo.Local
        );
        
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    // public async Task LowStockCount(string restaurantId = null)
    // {
    //     var stocknotif = await _itemStoreLocationService.AdminLowStockNotif(restaurantId);
    //     try
    //     {
    //         Console.WriteLine($"Running admin stock count at {DateTime.Now}");
    //         // Your implementation
    //     }
    //     catch (Exception ex)
    //     {
    //         Console.WriteLine($"Error in AdminStockCount: {ex.Message}");
    //         throw;
    //     }
    // }
    }

