using System.Net.Http.Json;

namespace JobFinder.Clients;

public class JobSourceHttpClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<JobSourceHttpClient> _logger;

    public JobSourceHttpClient(IHttpClientFactory httpClientFactory, ILogger<JobSourceHttpClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<string> FetchLatestJobsAsStringAsync
    (
        string sourceName,
        string relativeUri,
        HttpMethod? httpMethod = null,
        StringContent? stringContent = default,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            using var client = _httpClientFactory.CreateClient(sourceName);
            if (client is null)
            {
                return string.Empty;
            }
            using var requestMessage = new HttpRequestMessage()
            {
                Method = httpMethod ?? HttpMethod.Get,
                RequestUri = new Uri(relativeUri, UriKind.Relative),
                Content = stringContent
            };

            using var httpResponse = await client.SendAsync(requestMessage, cancellationToken);

            httpResponse.EnsureSuccessStatusCode();

            var response = await httpResponse.Content.ReadAsStringAsync();

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch jobs from {Source}", sourceName);
            return string.Empty;
        }
    }

    public async Task<TResponse?> FetchLatestJobsAsync<TResponse>
    (
        string sourceName,
        string relativeUri,
        HttpMethod? httpMethod = null,
        StringContent? stringContent = default,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            using var client = _httpClientFactory.CreateClient(sourceName);
            if (client is null)
            {
                return default;
            }
            using var requestMessage = new HttpRequestMessage()
            {
                Method = httpMethod ?? HttpMethod.Get,
                RequestUri = new Uri(relativeUri, UriKind.Relative),
                Content = stringContent
            };

            using var httpResponse = await client.SendAsync(requestMessage, cancellationToken);

            httpResponse.EnsureSuccessStatusCode();

            var response = await httpResponse.Content.ReadFromJsonAsync<TResponse>(cancellationToken);

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch jobs from {Source}", sourceName);
            return default;
        }
    }
}