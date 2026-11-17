using System.Text;
using JobFinder.Clients;
using JobFinder.Constants;
using JobFinder.Sources.Responses;
using JobFinder.Converters;
using JobFinder.Models;
using JobFinder.Sources.Interfaces;

namespace JobFinder.Sources.Implementations;

public class NoFluffJobsSource : IJobSource
{
    private readonly JobSourceHttpClient _jobSourceClient;

    private const string RelativeUri = "?pageFrom=1&withSalaryMatch=true&pageTo=1&pageSize=20&salaryCurrency=original&salaryPeriod=original&region=pl&language=pl-PL";
    private const string StringContent = "{\"criteriaSearch\":{\"city\":[\"warszawa\"],\"company\":[],\"category\":[\"backend\"],\"country\":[],\"employment\":[],\"seniority\":[\"trainee\", \"junior\", \"mid\"],\"requirement\":[\"C#\"],\"salary\":[],\"more\":[],\"applicationStatus\":[],\"keyword\":[],\"jobLanguage\":[],\"jobPosition\":[],\"province\":[],\"id\":[],\"withSalaryMatch\":[]}}";

    public NoFluffJobsSource(JobSourceHttpClient jobSourceClient)
    {
        _jobSourceClient = jobSourceClient;
    }

    public async Task<List<JobPost>?> FetchLatestJobsAsync(CancellationToken cancellationToken = default)
    {
        var response = await _jobSourceClient.FetchLatestJobsAsync<NoFluffJobsResponse>(JobSourceConstants.NoFluffJobs, RelativeUri, HttpMethod.Post, new StringContent(StringContent, Encoding.UTF8, "application/json"), cancellationToken);

        var mappedResponse = response?.ToJobPosts();

        return mappedResponse;
    }
}