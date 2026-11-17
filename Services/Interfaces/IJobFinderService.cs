namespace JobFinder.Services.Interfaces;

public interface IJobFinderService
{
    Task FetchAndSendLatestJobsAsync(CancellationToken cancellationToken = default);
}
