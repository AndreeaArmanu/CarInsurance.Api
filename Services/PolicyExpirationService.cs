using CarInsurance.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

public class PolicyExpiryNotifier : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<PolicyExpiryNotifier> _logger;

    public PolicyExpiryNotifier(IServiceProvider services, ILogger<PolicyExpiryNotifier> logger)
    {
        _services = services;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var now = DateOnly.FromDateTime(DateTime.UtcNow);

           
            var expiredPolicies = await db.Policies
                .Where(p => p.EndDate == now || p.EndDate == now.AddDays(-1)) 
                .ToListAsync(stoppingToken);

            foreach (var p in expiredPolicies)
            {
                _logger.LogInformation($"Policy {p.Id} for Car {p.CarId} expired on {p.EndDate}");
            }

            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }
}

