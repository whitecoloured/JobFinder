using JobFinder.Clients.Interfaces;
using JobFinder.Services.Interfaces;
using JobFinder.Data;
using JobFinder.Sources.Interfaces;
using JobFinder.Converters;
using Microsoft.EntityFrameworkCore;

namespace JobFinder.Services.Implementations;

public class JobFinderService : IJobFinderService
{
    private readonly IEnumerable<IJobSource> _jobSources;
    private readonly JobFinderContext _dbContext;
    private readonly ITelegramNotifier _telegramNotifier;
    private readonly ILogger<JobFinderService> _logger;

    public JobFinderService(
        IEnumerable<IJobSource> jobSources,
        JobFinderContext dbContext,
        ITelegramNotifier telegramNotifier,
        ILogger<JobFinderService> logger)
    {
        _jobSources = jobSources;
        _dbContext = dbContext;
        _telegramNotifier = telegramNotifier;
        _logger = logger;
    }

    public async Task FetchAndSendLatestJobsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting job fetch from configured sources");

        var fetchTasks = _jobSources
            .Select(source => source.FetchLatestJobsAsync(cancellationToken))
            .ToArray();

        var sourceResults = await Task.WhenAll(fetchTasks);

        var jobPosts = sourceResults
            .Where(posts => posts is not null)
            .SelectMany(posts => posts!)
            .ToList();

        _logger.LogInformation("Fetched {JobCount} jobs from {SourceCount} sources", jobPosts.Count, fetchTasks.Length);

        var presentJobPostKeys = await _dbContext.JobPostKeys.ToArrayAsync(cancellationToken);

        var newJobPosts = jobPosts
            .Where(jobPost => !presentJobPostKeys.Any(fetched =>
                fetched.Id == jobPost.Url && fetched.Source == jobPost.Source))
            .ToList();

        if (newJobPosts.Count == 0)
        {
            _logger.LogInformation("No new jobs found");
            return;
        }

        _logger.LogInformation("Sending {JobCount} new jobs to Telegram", newJobPosts.Count);
        await _telegramNotifier.SendLatestJobsAsync(newJobPosts, cancellationToken);

        var newJobPostKeys = newJobPosts.ToJobPostKeys();

        _dbContext.JobPostKeys.AddRange(newJobPostKeys);
        var savedCount = await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Saved {KeyCount} job keys to the database", savedCount);
    }
}
