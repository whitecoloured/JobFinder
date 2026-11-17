using JobFinder.Models;

namespace JobFinder.Clients.Interfaces;

public interface ITelegramNotifier
{
    Task SendLatestJobsAsync(List<JobPost> jobs, CancellationToken cancellationToken = default);
}