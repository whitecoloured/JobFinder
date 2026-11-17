using JobFinder.Constants;
using JobFinder.Models;
using JobFinder.Sources.Responses;

namespace JobFinder.Converters;

public static class JobPostConverter
{
    private const string JustJoinITOfferBaseUrl = "https://justjoin.it/job-offer/";
    private const string NoFluffJobsOfferBaseUrl = "https://nofluffjobs.com/pl/job/";

    public static List<JobPost> ToJobPosts(this JustJoinITResponse justJoinITResponse)
    {
        return justJoinITResponse.Data.Select(listing => new JobPost
        {
            Id = listing.Slug!,
            Title = listing.Title,
            Company = listing.CompanyName,
            Location = JoinNonEmpty(", ", listing.City, listing.WorkplaceType),
            Seniority = listing.ExperienceLevel,
            Salary = null,
            Skills = null,
            Url = !string.IsNullOrWhiteSpace(listing.ApplyUrl)
                ? listing.ApplyUrl
                : string.IsNullOrWhiteSpace(listing.Slug) ? null : JustJoinITOfferBaseUrl + listing.Slug,
            Source = JobSourceConstants.JustJoinIT,
            PostedAt = listing.PublishedAt == default ? null : listing.PublishedAt,
        }).ToList();
    }

    public static List<JobPost> ToJobPosts(this NoFluffJobsResponse noFluffJobsResponse)
    {
        return noFluffJobsResponse.Postings.Select(listing => new JobPost
        {
            Id = listing.Id!,
            Title = listing.Title,
            Company = listing.Name,
            Location = listing.FullyRemote
                ? "Remote"
                : JoinNonEmpty(", ", listing.Regions?.ToArray() ?? []),
            Seniority = JoinNonEmpty(", ", listing.Seniority?.ToArray() ?? []),
            Salary = null,
            Skills = listing.Technology,
            Url = string.IsNullOrWhiteSpace(listing.Url) ? null : NoFluffJobsOfferBaseUrl + listing.Url,
            Source = JobSourceConstants.NoFluffJobs,
            PostedAt = listing.Posted > 0
                ? DateTimeOffset.FromUnixTimeMilliseconds(listing.Posted).UtcDateTime
                : null,
        }).ToList();
    }

    public static List<JobPost> ToJobPosts(this LinkedInResponse linkedInResponse)
    {
        return linkedInResponse.Postings.Select(listing => new JobPost
        {
            Id = listing.JobId!,
            Title = listing.Title,
            Company = listing.CompanyName,
            Location = listing.Location,
            Seniority = null, // not present on LinkedIn search cards
            Salary = listing.Salary,
            Skills = null, // not present on LinkedIn search cards
            Url = listing.Url,
            Source = JobSourceConstants.LinkedIn,
            PostedAt = listing.PostedAt,
        }).ToList();
    }

    public static List<JobPost> ToJobPosts(this PracujPlResponse pracujPlResponse)
    {
        return pracujPlResponse.GroupedOffers.Select(offer => new JobPost
        {
            Id = Guid.CreateVersion7().ToString(),
            Title = offer.JobTitle,
            Company = offer.CompanyName,
            // One grouped offer can be published for several workplaces
            Location = JoinNonEmpty(", ", offer.Offers?.Select(o => o.DisplayWorkplace).Distinct().ToArray() ?? [])
                ?? (offer.IsRemoteWorkAllowed ? "Remote" : null),
            Seniority = JoinNonEmpty(", ", offer.PositionLevels?.ToArray() ?? []),
            Salary = offer.SalaryDisplayText,
            Skills = null, // not present on Pracuj.pl search page
            Url = offer.Offers?.FirstOrDefault()?.OfferAbsoluteUri,
            Source = JobSourceConstants.PracujPl,
            PostedAt = offer.InitialPublicated == default ? null : offer.InitialPublicated.UtcDateTime,
        }).ToList();
    }

    private static string? JoinNonEmpty(string separator, params string?[] values)
    {
        var result = string.Join(separator, values.Where(value => !string.IsNullOrWhiteSpace(value)));
        return result.Length == 0 ? null : result;
    }
}
