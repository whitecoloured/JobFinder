using JobFinder.Clients;
using JobFinder.Constants;
using JobFinder.Sources.Responses;
using JobFinder.Converters;
using JobFinder.Extensions;
using JobFinder.Models;
using JobFinder.Sources.Interfaces;

namespace JobFinder.Sources.Implementations;

public class LinkedInSource : IJobSource
{
    private readonly JobSourceHttpClient _jobSourceClient;

    private const string RelativeUri = "?keywords=.NET%20developer&location=Warsaw%2C%20Masovian%20Voivodeship%2C%20Poland&distance=30&f_E=2%2C3%2C4&f_TPR=r86400&sortBy=DD&start=0";
    private const string JobUrnPrefix = "urn:li:jobPosting:";

    public LinkedInSource(JobSourceHttpClient jobSourceClient)
    {
        _jobSourceClient = jobSourceClient;
    }

    public async Task<List<JobPost>?> FetchLatestJobsAsync(CancellationToken cancellationToken = default)
    {
        var stringResponse = await _jobSourceClient.FetchLatestJobsAsStringAsync(JobSourceConstants.LinkedIn, RelativeUri, cancellationToken: cancellationToken);

        var document = stringResponse.ToHtmlDocument();

        var postings = document.QuerySelectorAll("div.base-card")
            .Select(card => new LinkedInListing
            {
                JobId = card.GetAttribute("data-entity-urn")?.Replace(JobUrnPrefix, string.Empty),
                Title = card.GetTextOrNull("h3.base-search-card__title"),
                CompanyName = card.GetTextOrNull("h4.base-search-card__subtitle"),
                Location = card.GetTextOrNull("span.job-search-card__location"),
                Salary = card.GetTextOrNull("span.job-search-card__salary-info"),
                Url = card.GetAttributeOrNull("a.base-card__full-link", "href").WithoutQuery(),
                PostedAt = card.GetDateOrNull("time[datetime]", "datetime", "yyyy-MM-dd"),
            })
            .ToList();

        var response = new LinkedInResponse { Postings = postings };

        var mappedResponse = response?.ToJobPosts();

        return mappedResponse;
    }
}