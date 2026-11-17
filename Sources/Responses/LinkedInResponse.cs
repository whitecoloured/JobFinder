namespace JobFinder.Sources.Responses;

public class LinkedInResponse
{
    public required List<LinkedInListing> Postings { get; set; }
}

public class LinkedInListing
{
    public string? JobId { get; set; }

    public string? Title { get; set; }

    public string? CompanyName { get; set; }

    public string? Location { get; set; }

    public string? Salary { get; set; }

    public string? Url { get; set; }

    public DateTime? PostedAt { get; set; }
}
