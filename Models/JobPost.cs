namespace JobFinder.Models;

public class JobPost
{
    public required string Id { get; init; }

    public string? Title { get; init; }

    public string? Company { get; init; }

    public string? Location { get; init; }

    public string? Seniority { get; init; }

    public string? Salary { get; init; }

    public string? Skills { get; init; }

    public string? Url { get; init; }

    public required string Source { get; init; }

    public DateTime? PostedAt { get; init; }
}
