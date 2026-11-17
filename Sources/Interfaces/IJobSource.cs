using JobFinder.Models;

namespace JobFinder.Sources.Interfaces;

public interface IJobSource
{
    Task<List<JobPost>?> FetchLatestJobsAsync(CancellationToken cancellationToken = default);
}
