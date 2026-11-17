using System.Text.Json;
using JobFinder.Clients;
using JobFinder.Constants;
using JobFinder.Sources.Responses;
using JobFinder.Converters;
using JobFinder.Extensions;
using JobFinder.Models;
using JobFinder.Sources.Interfaces;

namespace JobFinder.Sources.Implementations;

public class PracujPlSource : IJobSource
{
    private readonly JobSourceHttpClient _jobSourceClient;

    private const string RelativeUri = ".net;kw/warszawa;wp?rd=30";
    private const string GroupedOffersProperty = "groupedOffers";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public PracujPlSource(JobSourceHttpClient jobSourceClient)
    {
        _jobSourceClient = jobSourceClient;
    }

    public async Task<List<JobPost>?> FetchLatestJobsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var stringResponse = await _jobSourceClient.FetchLatestJobsAsStringAsync(JobSourceConstants.PracujPl, RelativeUri, cancellationToken: cancellationToken);

            // Raw TextContent (not GetTextOrNull) so whitespace inside JSON string values is preserved
            var nextData = stringResponse.ToHtmlDocument().QuerySelector("script#__NEXT_DATA__")?.TextContent;

            if (string.IsNullOrWhiteSpace(nextData))
            {
                // Most likely a Cloudflare challenge page ("Just a moment...") instead of the real one
                throw new InvalidOperationException("__NEXT_DATA__ not found on the page");
            }

            using var json = JsonDocument.Parse(nextData);
            var groupedOffers = json.RootElement.FindProperty(GroupedOffersProperty);

            var response = new PracujPlResponse
            {
                GroupedOffers = groupedOffers?.Deserialize<List<PracujGroupedOffer>>(JsonOptions) ?? []
            };

            var mappedResponse = response?.ToJobPosts();

            return mappedResponse;
        }
        catch (Exception)
        {
            return [];
        }
    }
}