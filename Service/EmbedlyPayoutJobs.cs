using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using Service.Contracts;
using Hangfire;

public class EmbedlyPayoutJobs : IHostedService
{
    private readonly ILogger<EmbedlyPayoutJobs> _logger;
    private readonly IServiceProvider _serviceProvider;

    public EmbedlyPayoutJobs(ILogger<EmbedlyPayoutJobs> logger, IConfiguration configuration, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        RecurringJob.AddOrUpdate<IEmbedlyPayoutService>(
            "full-EmbedlyPayout-count",
            service => service.ClientPayoutV3(true),
            "0 2 * * *", //run everyday at 2am
            TimeZoneInfo.Local
        );
        
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
    }

