namespace JobFinder.Sources.Responses;

public class NoFluffJobsResponse
{
    public required List<NoFluffJobsListing> Postings { get; set; }
};

public class NoFluffJobsListing
{
    public string? Id { get; set; }

    public string? Name { get; set; }

    // public Location location { get; set; }
    public long Posted { get; set; }

    public long Renewed { get; set; }

    public string? Title { get; set; }

    public string? Technology { get; set; }

    public string? Category { get; set; }

    public List<string>? Seniority { get; set; }

    public string? Url { get; set; }

    public List<string>? Regions { get; set; }

    public bool FullyRemote { get; set; }

    // public Salary salary { get; set; }
    // public List<string> flavors { get; set; }
    // public bool topInSearch { get; set; }
    // public bool highlighted { get; set; }
    // public bool help4Ua { get; set; }
    // public string reference { get; set; }
    // public bool searchBoost { get; set; }
    // public bool onlineInterviewAvailable { get; set; }
    // public Tiles tiles { get; set; }
}
