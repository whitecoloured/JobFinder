using JobFinder.Clients;
using JobFinder.Constants;
using JobFinder.Sources.Responses;
using JobFinder.Converters;
using JobFinder.Models;
using JobFinder.Sources.Interfaces;

namespace JobFinder.Sources.Implementations;

public class JustJoinITSource : IJobSource
{
    private readonly JobSourceHttpClient _jobSourceClient;

    private const string RelativeUri = "?sortBy=newest&from=0&itemsCount=100&languages=en&categories=net&experienceLevels=junior&experienceLevels=middle&city=Warszawa";

    public JustJoinITSource(JobSourceHttpClient jobSourceClient)
    {
        _jobSourceClient = jobSourceClient;
    }

    public async Task<List<JobPost>?> FetchLatestJobsAsync(CancellationToken cancellationToken = default)
    {
        var response = await _jobSourceClient.FetchLatestJobsAsync<JustJoinITResponse>(JobSourceConstants.JustJoinIT, RelativeUri, cancellationToken: cancellationToken);

        var mappedResponse = response?.ToJobPosts();

        return mappedResponse;
    }
}