using JobFinder.Services.Interfaces;

namespace JobFinder;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceScopeFactory _serviceScopeFactory;

    private const int Timeout = 1000 * 60 * 60;

    public Worker(ILogger<Worker> logger, IServiceScopeFactory serviceScopeFactory)
    {
        _logger = logger;
        _serviceScopeFactory = serviceScopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = _serviceScopeFactory.CreateAsyncScope();
                
                var jobFinderService = scope.ServiceProvider.GetRequiredService<IJobFinderService>();

                await jobFinderService.FetchAndSendLatestJobsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError("An error occured in the background service: {ErrorMessage}", ex.Message);
            }
            await Task.Delay(Timeout, stoppingToken);
        }
    }
}
